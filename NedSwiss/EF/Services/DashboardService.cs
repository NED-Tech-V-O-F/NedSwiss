using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Interfaces;

namespace NedSwiss.EF.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardDto> GetDashboardDataAsync()
        {
            var now = DateTime.Now;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var yearStart = new DateTime(now.Year, 1, 1);

            var clientCount = await _unitOfWork.Clients.GetQueryable(null).CountAsync();
            var employeeCount = await _unitOfWork.Employees.GetQueryable(null).CountAsync();

            var tasks = await _unitOfWork.Tasks.GetQueryable(null).ToListAsync();
            var completedTasks = tasks.Count(t => t.TaskStatus == "مكتملة");
            var inProgressTasks = tasks.Count(t => t.TaskStatus == "قيد_التنفيذ");
            var unCompletedTasks = tasks.Count(t => t.TaskStatus == "غير_مكتملة");
            var totalTasks = tasks.Count;
            var tasksCompletionPercent = totalTasks > 0 ? (int)Math.Round((double)completedTasks / totalTasks * 100) : 0;

            var revenues = await _unitOfWork.Revenues.GetQueryable(null).ToListAsync();
            var totalRevenues = revenues.Sum(r => r.Amount);
            var totalExpenses = await _unitOfWork.Expenses.GetQueryable(null).SumAsync(e => (decimal?)e.Amount) ?? 0;

            var monthlyEarnings = revenues.Where(r => r.Date >= monthStart).Sum(r => r.Amount);
            var annualEarnings = revenues.Where(r => r.Date >= yearStart).Sum(r => r.Amount);

            var revenueSources = revenues
                .GroupBy(r => r.PaymentMethod.ToString())
                .Select(g => new RevenueSourceDto
                {
                    PaymentMethod = g.Key,
                    Amount = g.Sum(r => r.Amount)
                }).ToList();

            // Top employees by amount for current month
            var tasksThisMonth = tasks.Where(t => t.DoneAt.HasValue && t.DoneAt.Value >= monthStart).ToList();
            var topEmployees = tasksThisMonth
                .GroupBy(t => t.Responsible)
                .Select(g =>
                {
                    var employeeName = g.Key;
                    var taskIds = g.Select(t => t.Id).ToList();
                    var amount = g
                        .Where(g => g.DoneAt >= monthStart )
                        .Sum(g => g.TaskPrice);
                    return new TopEmployeeDto
                    {
                        Name = employeeName,
                        TasksDone = g.Count(),
                        Amount = amount
                    };
                })
                .OrderByDescending(e => e.Amount)
                .Take(5)
                .ToList();

            // Calculate monthly earnings for the area chart
            var monthlyEarningsData = new List<MonthlyEarningDto>();
            var currentYear = now.Year;

            for (int month = 1; month <= 12; month++)
            {
                var firstDay = new DateTime(currentYear, month, 1);
                var lastDay = firstDay.AddMonths(1).AddDays(-1);

                var monthlyAmount = revenues
                    .Where(r => r.Date >= firstDay && r.Date <= lastDay)
                    .Sum(r => r.Amount);

                monthlyEarningsData.Add(new MonthlyEarningDto
                {
                    Month = firstDay.ToString("MMM"),
                    Amount = monthlyAmount
                });
            }


            return new DashboardDto
            {
                ClientCount = clientCount,
                EmployeeCount = employeeCount,
                CompletedTasks = completedTasks,
                InProgressTasks = inProgressTasks,
                UnCompletedTasks = unCompletedTasks,
                TotalRevenues = totalRevenues,
                TotalExpenses = totalExpenses,
                NetProfit = totalRevenues - totalExpenses,
                MonthlyEarnings = monthlyEarnings,
                AnnualEarnings = annualEarnings,
                TasksCompletionPercent = tasksCompletionPercent,
                RevenueSources = revenueSources,
                TopEmployees = topEmployees,
                Earnings = monthlyEarningsData

            };
        }


    }
}
