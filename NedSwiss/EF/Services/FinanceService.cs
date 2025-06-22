using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Enums;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.Core.Models.ViewModels.Finance;

namespace NedSwiss.EF.Services
{
    public class FinanceService : IFinanceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FinanceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> DeleteExpenseAsync(int expenseId) // deletedByUserName for auditing (optional)
        {
            var expense = await _unitOfWork.Expenses.GetByIdAsync(expenseId);
            if (expense == null)
            {
                return false; // Task not found
            }


            await _unitOfWork.Expenses.DeleteAsync(expense); // Mark as updated for soft delete
            await _unitOfWork.CompleteAsync();
            return true;


        }
        public async Task<bool> DeleteRevenueAsync(int revenueId) // deletedByUserName for auditing (optional)
        {
            var revenue = await _unitOfWork.Revenues.GetByIdAsync(revenueId);
            if (revenue == null)
            {
                return false; // Task not found
            }


            await _unitOfWork.Revenues.DeleteAsync(revenue); // Mark as updated for soft delete
            await _unitOfWork.CompleteAsync();
            return true;


        }
        public async Task<ProfitLossViewModel> GetProfitLossAsync()
        {
            var revenues = await _unitOfWork.Revenues.GetQueryable(null).Include(r=>r.Client).OrderByDescending(r=>r.Id).ToListAsync();
            var expenses = await _unitOfWork.Expenses.GetQueryable(null).OrderByDescending(e => e.Id).ToListAsync();

            var revenueItems = revenues.Select(r => new RevenueItem
            {
                Date = r.Date,
                ClientName = r.Client.Name,
                Amount = r.Amount
            }).Take(5).ToList();

            var expenseItems = expenses.Select(e => new ExpenseItem
            {
                Date = e.Date,
                SupplierName = e.SupplierName,
                Amount = e.Amount
            }).Take(5).ToList();

            return new ProfitLossViewModel
            {
                TotalRevenues = revenues.Sum(r => r.Amount),
                TotalExpenses = expenses.Sum(e => e.Amount),
                Profit = revenues.Sum(r => r.Amount) - expenses.Sum(e => e.Amount),
                Revenues = revenueItems,
                Expenses = expenseItems
            };
        }

        public async Task<RevenuePagedResultDto> GetRevenuesPagedAsync(
                  int page,
                  int pageSize,
                  string search,
                  string paymentMethodFilter,
                  string statusFilter,
                  DateTime? fromDate,
                  DateTime? toDate)
        {
            var query = _unitOfWork.Revenues.GetQueryable(null); // EAGER LOAD CLIENT
            ;

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(r => 
                                         r.ProductService.Contains(search) ||
                                         r.Client!=null&&r.Client.Name.Contains(search)); // If ClientName is a direct string property

            if (!string.IsNullOrWhiteSpace(paymentMethodFilter) && Enum.TryParse<PaymentMethod>(paymentMethodFilter, out var pmEnum))
                query = query.Where(r => r.PaymentMethod == pmEnum);

            if (!string.IsNullOrWhiteSpace(statusFilter) && Enum.TryParse<FinanceStatus>(statusFilter, out var fsEnum))
                query = query.Where(r => r.Status == fsEnum);

            if (fromDate.HasValue)
                query = query.Where(r => r.Date >= fromDate.Value.Date); // Compare Date parts

            if (toDate.HasValue)
                query = query.Where(r => r.Date < toDate.Value.Date.AddDays(1)); // Up to the end of toDate

            var overallTotalAmount = await query.SumAsync(r => (decimal?)r.Amount) ?? 0;

            var totalCount = await query.CountAsync();

            var revenuesData = await query
                .Include(r => r.Client) // Eager load Client to avoid N+1 issues
                .OrderByDescending(r => r.Date)
                .ThenByDescending(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RevenueViewModel // Mapping to ViewModel directly, or use a simple DTO first
                {
                    Id = r.Id,
                    ClientId = r.ClientId, // Pass ClientId if needed in ViewModel
                    ClientName = r.Client != null ? r.Client.Name : "N/A",
                    Date = r.Date,
                    ProductService = r.ProductService,
                    Amount = r.Amount,
                    PaymentMethod = r.PaymentMethod,
                    Status = r.Status,
                    Notes = r.Notes
                })
                .OrderByDescending(r => r.Date)
                .ToListAsync();

            var currentPageTotalAmount = revenuesData.Sum(r => r.Amount);

            return new RevenuePagedResultDto
            {
                Revenues = revenuesData,
                TotalCount = totalCount,
                PageIndex = page,
                PageSize = pageSize,
                OverallTotalAmount = overallTotalAmount,
                CurrentPageTotalAmount = currentPageTotalAmount
            };
        }
        public async System.Threading.Tasks.Task AddRevenueAsync(RevenueCreateViewModel model)
        {
            var revenue = new Revenue
            {
                ClientId = model.ClientId, // Use the ID

                //ClientName = model.ClientName,
                Date = model.Date,
                ProductService = model.ProductService,
                Amount = model.Amount,
                PaymentMethod = model.PaymentMethod,
                Status = model.Status,
                Notes = model.Notes
            };
            await _unitOfWork.Revenues.AddAsync(revenue);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<RevenueEditViewModel> GetRevenueEditViewModelAsync(int id)
        {
            var revenue = await _unitOfWork.Revenues.GetQueryable(r => r.Id == id).Include(r=>r.Client).FirstOrDefaultAsync();
            if (revenue == null) return null;
            return new RevenueEditViewModel
            {
                Id = revenue.Id,
                ClientId = revenue.ClientId ?? 0, // Ensure ClientId is present
                ClientName = revenue.Client?.Name ?? "N/A (Client not found)", // Display Client's N                Date = revenue.Date,
                ProductService = revenue.ProductService,
                Amount = revenue.Amount,
                PaymentMethod = revenue.PaymentMethod,
                Status = revenue.Status,
                Date = revenue.Date,
                Notes = revenue.Notes
            };
        }

        public async Task<bool> EditRevenueAsync(RevenueEditViewModel model)
        {
            var revenue = await _unitOfWork.Revenues.GetQueryable(r => r.Id == model.Id).FirstOrDefaultAsync();
            if (revenue == null) return false;
            revenue.Date = model.Date;
            revenue.ProductService = model.ProductService;
            revenue.Amount = model.Amount;
            revenue.PaymentMethod = model.PaymentMethod;
            revenue.Status = model.Status;
            revenue.Notes = model.Notes;
            _unitOfWork.Revenues.Update(revenue);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<ExpensePagedResultDto> GetExpensesPagedAsync(
                  int page,
                  int pageSize,
                  string search,
                  string paymentMethodFilter,
                  string statusFilter,
                  DateTime? fromDate,
                  DateTime? toDate)
        {
            var query = _unitOfWork.Expenses.GetQueryable(null);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.SupplierName.Contains(search) || e.ProductService.Contains(search));

          

            if (!string.IsNullOrWhiteSpace(paymentMethodFilter) && Enum.TryParse<PaymentMethod>(paymentMethodFilter, out var pmEnum))
                query = query.Where(e => e.PaymentMethod == pmEnum);

            if (!string.IsNullOrWhiteSpace(statusFilter) && Enum.TryParse<FinanceStatus>(statusFilter, out var fsEnum))
                query = query.Where(e => e.Status == fsEnum);

            if (fromDate.HasValue)
                query = query.Where(e => e.Date >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(e => e.Date < toDate.Value.Date.AddDays(1));


            var overallTotalAmount = await query.SumAsync(e => (decimal?)e.Amount) ?? 0;
            var totalCount = await query.CountAsync();

            var expensesData = await query
                .OrderByDescending(e => e.Date)
                .ThenByDescending(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new ExpenseViewModel // Mapping to ViewModel or simple DTO
                {
                    Id = e.Id,
                    SupplierName = e.SupplierName,
                    Date = e.Date,
                    ProductService = e.ProductService,
                    Amount = e.Amount,
                    PaymentMethod = e.PaymentMethod,
                    Status = e.Status,
                    Notes = e.Notes
                })
                .OrderByDescending(e => e.Date)
                .ToListAsync();

            var currentPageTotalAmount = expensesData.Sum(e => e.Amount);

            return new ExpensePagedResultDto
            {
                Expenses = expensesData,
                TotalCount = totalCount,
                PageIndex = page,
                PageSize = pageSize,
                OverallTotalAmount = overallTotalAmount,
                CurrentPageTotalAmount = currentPageTotalAmount
            };
        }
        public async System.Threading.Tasks.Task AddExpenseAsync(ExpenseCreateViewModel model)
        {
            var expense = new Expense
            {
                SupplierName = model.SupplierName,
                Date = model.Date,
                ProductService = model.ProductService,
                Amount = model.Amount,
                PaymentMethod = model.PaymentMethod,
                Status = model.Status,
                Notes = model.Notes
            };
            await _unitOfWork.Expenses.AddAsync(expense);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<ExpenseEditViewModel> GetExpenseEditViewModelAsync(int id)
        {
            var expense = await _unitOfWork.Expenses.GetQueryable(e => e.Id == id).FirstOrDefaultAsync();
            if (expense == null) return null;
            return new ExpenseEditViewModel
            {
                Id = expense.Id,
                SupplierName = expense.SupplierName,
                Date = expense.Date,
                ProductService = expense.ProductService,
                Amount = expense.Amount,
                PaymentMethod = expense.PaymentMethod,
                Status = expense.Status,
                Notes = expense.Notes
            };
        }

        public async Task<bool> EditExpenseAsync(ExpenseEditViewModel model)
        {
            var expense = await _unitOfWork.Expenses.GetQueryable(e => e.Id == model.Id).FirstOrDefaultAsync();
            if (expense == null) return false;
            expense.SupplierName = model.SupplierName;
            expense.Date = model.Date;
            expense.ProductService = model.ProductService;
            expense.Amount = model.Amount;
            expense.PaymentMethod = model.PaymentMethod;
            expense.Status = model.Status;
            expense.Notes = model.Notes;
            _unitOfWork.Expenses.Update(expense);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<string>> SearchClientsAsync(string term)
        {
            return await _unitOfWork.Clients.GetQueryable(c => c.Name.Contains(term))
                .OrderBy(c => c.Name)
                .Select(c => c.Name)
                .Take(10)
                .ToListAsync();
        }

        public async Task<IEnumerable<string>> SearchSuppliersAsync(string term)
        {
            return await _unitOfWork.Expenses.GetQueryable(e => e.SupplierName.Contains(term))
                .OrderBy(e => e.SupplierName)
                .Select(e => e.SupplierName)
                .Distinct()
                .Take(10)
                .ToListAsync();
        }
        public async Task<FinanceDashboardStatsViewModel> GetDashboardStatsAsync()
        {
            var today = DateTime.Today;
            var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1); // End of the current month

            var revenueThisMonth = await _unitOfWork.Revenues
                .GetQueryable(r => r.Date >= firstDayOfMonth && r.Date <= lastDayOfMonth && r.Status == FinanceStatus.Paid) // Only Paid revenues
                .SumAsync(r => (decimal?)r.Amount) ?? 0;

            var expensesThisMonth = await _unitOfWork.Expenses
                .GetQueryable(e => e.Date >= firstDayOfMonth && e.Date <= lastDayOfMonth && e.Status == FinanceStatus.Paid) // Only Paid expenses
                .SumAsync(e => (decimal?)e.Amount) ?? 0;

            return new FinanceDashboardStatsViewModel
            {
                TotalRevenueThisMonth = revenueThisMonth,
                TotalExpensesThisMonth = expensesThisMonth
            };
        }

    }
}
