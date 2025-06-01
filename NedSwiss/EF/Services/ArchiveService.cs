using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using NedSwiss.Core.DTOs.Archive;
using NedSwiss.Core.Enums;
using NedSwiss.Core.Interfaces;

namespace NedSwiss.EF.Services
{
    public class ArchiveService : IArchiveService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ArchiveService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private string FormatId(string prefix, int id)
        {
            return $"{prefix}-{id:D4}"; // e.g., TSK-0001
        }

        public async Task<byte[]> GenerateExcelExportAsync(ExportDataType dataType, DateTime startDate, DateTime endDate)
        {
            // Ensure endDate includes the whole day
            var inclusiveEndDate = endDate.Date.AddDays(1).AddTicks(-1);

            using var workbook = new XLWorkbook();
            var worksheetName = $"{dataType} {startDate:yyyy-MM-dd} {endDate:yyyy-MM-dd}";

            switch (dataType)
            {
                case ExportDataType.Clients:
                    var clients = await _unitOfWork.Clients.GetQueryable(
                        c => c.CreatedAt >= startDate.Date && c.CreatedAt <= inclusiveEndDate)
                        .OrderBy(c => c.CreatedAt)
                        .Select(c => new ClientArchiveDto
                        {
                            FormattedId = "NS-" + c.Id.ToString("D4"),
                            Name = c.Name,
                            Business = c.Business,
                            Recommendation = c.Recommendation.ToString(),
                            Services = c.Services,
                            Contact = c.Contact,
                            Category = c.Category.ToString(),
                            LastContact = c.LastContact,
                            ContactType = c.ContactType.ToString(),
                            Notes = c.Notes,
                            CreatedAt = c.CreatedAt.ToString("yyyy-MM-dd HH:mm")
                        }).ToListAsync();
                    var wsClients = workbook.Worksheets.Add(worksheetName);
                    wsClients.Cell(1, 1).InsertTable(clients);
                    wsClients.Columns().AdjustToContents();
                    break;

                case ExportDataType.Employees:
                    var employees = await _unitOfWork.Employees.GetQueryable(
                        e => e.CreatedAt >= startDate.Date && e.CreatedAt <= inclusiveEndDate)
                        .Include(e => e.ApplicationUser) // To get Email
                        .OrderBy(e => e.CreatedAt)
                        .Select(e => new EmployeeArchiveDto
                        {
                            FormattedId = "EMP-" + e.Id.ToString("D4"),
                            Name = e.Name,
                            Position = e.Position,
                            Department = e.Department,
                            Email = e.ApplicationUser.Email, // Assuming this path is correct
                            IsActive = e.IsActive ? "Yes" : "No",
                            Notes = e.Notes,
                            CreatedAt = e.CreatedAt.ToString("yyyy-MM-dd HH:mm")
                        }).ToListAsync();
                    var wsEmployees = workbook.Worksheets.Add(worksheetName);
                    wsEmployees.Cell(1, 1).InsertTable(employees);
                    wsEmployees.Columns().AdjustToContents();
                    break;

                case ExportDataType.Tasks:
                    var tasks = await _unitOfWork.Tasks.GetQueryable(
                        // Filter by DoneAt for tasks. If a task is not done, DoneAt will be null.
                        t => t.DoneAt.HasValue && t.DoneAt.Value.Date >= startDate.Date && t.DoneAt.Value.Date <= endDate.Date)
                        .Include(t => t.Client)
                        .Include(t => t.AssignedEmployee) // If you want assigned employee details
                        .OrderBy(t => t.DoneAt)
                        .Select(t => new TaskArchiveDto
                        {
                            FormattedId = "TSK-" + t.Id.ToString("D4"),
                            ClientName = t.Client != null ? t.Client.Name : "N/A",
                            TaskDescription = t.TaskDescription,
                            Priority = t.Priority,
                            Deadline = t.Deadline.ToString("yyyy-MM-dd"),
                            DoneAt = t.DoneAt.HasValue ? t.DoneAt.Value.ToString("yyyy-MM-dd HH:mm") : "N/A",
                            Responsible = t.Responsible, // Or t.AssignedEmployee.Name if preferred
                            TaskStatus = t.TaskStatus,
                            DeadlineStatus = t.DeadlineStatus,
                            TaskPrice = t.TaskPrice,
                            Comments = t.Comments
                        }).ToListAsync();
                    var wsTasks = workbook.Worksheets.Add(worksheetName);
                    wsTasks.Cell(1, 1).InsertTable(tasks);
                    wsTasks.Columns().AdjustToContents();
                    break;

                case ExportDataType.Revenues:
                    var revenues = await _unitOfWork.Revenues.GetQueryable(
                        r => r.Date.Date >= startDate.Date && r.Date.Date <= endDate.Date)
                        .Include(r=>r.Client)
                        .OrderBy(r => r.Date)
                        .Select(r => new RevenueArchiveDto
                        {
                            FormattedId = "REV-" + r.Id.ToString("D4"),
                            ClientName = r.Client.Name, // Assuming ClientName is string. If ClientId, include Client then r.Client.Name
                            Date = r.Date.ToString("yyyy-MM-dd"),
                            ProductService = r.ProductService,
                            Amount = r.Amount,
                            PaymentMethod = r.PaymentMethod.ToString(),
                            Status = r.Status.ToString(),
                            Notes = r.Notes
                        }).ToListAsync();
                    var wsRevenues = workbook.Worksheets.Add(worksheetName);
                    wsRevenues.Cell(1, 1).InsertTable(revenues);
                    wsRevenues.Columns().AdjustToContents();
                    break;

                case ExportDataType.Expenses:
                    var expenses = await _unitOfWork.Expenses.GetQueryable(
                        e => e.Date.Date >= startDate.Date && e.Date.Date <= endDate.Date)
                        .OrderBy(e => e.Date)
                        .Select(e => new ExpenseArchiveDto
                        {
                            FormattedId = "EXP-" + e.Id.ToString("D4"),
                            SupplierName = e.SupplierName,
                            Date = e.Date.ToString("yyyy-MM-dd"),
                            ProductService = e.ProductService,
                            Amount = e.Amount,
                            PaymentMethod = e.PaymentMethod.ToString(),
                            Status = e.Status.ToString(),
                            Notes = e.Notes
                        }).ToListAsync();
                    var wsExpenses = workbook.Worksheets.Add(worksheetName);
                    wsExpenses.Cell(1, 1).InsertTable(expenses);
                    wsExpenses.Columns().AdjustToContents();
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(dataType), "Invalid data type for export.");
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
