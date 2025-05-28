using Microsoft.AspNetCore.Mvc;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models.ViewModels;
using System.Threading.Tasks;

namespace NedSwiss.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var dto = await _dashboardService.GetDashboardDataAsync();
            var vm = new DashboardViewModel
            {
                ClientCount = dto.ClientCount,
                EmployeeCount = dto.EmployeeCount,
                CompletedTasks = dto.CompletedTasks,
                InProgressTasks = dto.InProgressTasks,
                UnCompletedTasks = dto.UnCompletedTasks,
                TotalRevenues = dto.TotalRevenues,
                TotalExpenses = dto.TotalExpenses,
                NetProfit = dto.NetProfit,
                AnnualEarnings = dto.AnnualEarnings,
                MonthlyEarnings = dto.MonthlyEarnings,
                TasksCompletionPercent = dto.TasksCompletionPercent,
                RevenueSources = dto.RevenueSources.Select(r => new RevenueSourceViewModel
                {
                    PaymentMethod = r.PaymentMethod,
                    Amount = r.Amount
                }).ToList(),
                TopEmployees = dto.TopEmployees.Select(e => new TopEmployeeViewModel
                {
                    Name = e.Name,
                    TasksDone = e.TasksDone,
                    Amount = e.Amount
                }).ToList(),
                MonthlyEarningsChart = dto.Earnings.Select(m => new MonthlyEarningViewModel
                {
                    Month = m.Month,
                    Amount = m.Amount
                }).ToList()
            };
            return View(vm);
        }
    }
}
