using Microsoft.AspNetCore.Mvc;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models.ViewModels.Finance;
using System.Threading.Tasks;

namespace NedSwiss.Controllers
{
    public class FinanceController : Controller
    {
        private readonly IFinanceService _financeService;

        public FinanceController(IFinanceService financeService)
        {
            _financeService = financeService;
        }

        public async Task<IActionResult> Index() // Updated to show stats
        {
            var stats = await _financeService.GetDashboardStatsAsync();
            return View(stats); // Pass stats to the Finance/Index.cshtml view
        }

        public async Task<IActionResult> ProfitLoss()
        {
            var vm = await _financeService.GetProfitLossAsync();
            return View(vm);
        }

        public async Task<IActionResult> Revenues(
                   int page = 1,
                   int pageSize = 10,
                   string search = "",
                   string paymentMethod = "",
                   string status = "",
                   DateTime? fromDate = null,
                   DateTime? toDate = null)
        {
            var result = await _financeService.GetRevenuesPagedAsync(page, pageSize, search, paymentMethod, status, fromDate, toDate);

            ViewBag.TotalCount = result.TotalCount;
            ViewBag.PageIndex = result.PageIndex; // Corrected from Page
            ViewBag.PageSize = result.PageSize;
            ViewBag.OverallTotalAmount = result.OverallTotalAmount;
            ViewBag.CurrentPageTotalAmount = result.CurrentPageTotalAmount;
            ViewBag.Search = search;
            ViewBag.PaymentMethod = paymentMethod;
            ViewBag.Status = status;
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            ViewBag.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);


            return View(result.Revenues);
        }

        [HttpGet]
        public IActionResult AddRevenue()
        {
            return View(new RevenueCreateViewModel { Date=DateTime.Now});
        }

        [HttpPost]
        public async Task<IActionResult> AddRevenue(RevenueCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _financeService.AddRevenueAsync(model);
            TempData["Message"] = "Revenue added successfully!";
            return RedirectToAction("Revenues");
        }

        [HttpGet]
        public async Task<IActionResult> EditRevenue(int id)
        {
            var vm = await _financeService.GetRevenueEditViewModelAsync(id);
            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> EditRevenue(RevenueEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _financeService.EditRevenueAsync(model);
            if (!result)
            {
                TempData["Message"] = "Failed to update revenue.";
                return View(model);
            }
            TempData["Message"] = "Revenue updated successfully!";
            return RedirectToAction("Revenues");
        }

        public async Task<IActionResult> Expenses(
                  int page = 1,
                  int pageSize = 10,
                  string search = "",
                  string paymentMethod = "",
                  string status = "",
                  DateTime? fromDate = null,
                  DateTime? toDate = null)
        {
            var result = await _financeService.GetExpensesPagedAsync(page, pageSize, search, paymentMethod, status, fromDate, toDate);

            ViewBag.TotalCount = result.TotalCount;
            ViewBag.PageIndex = result.PageIndex; // Corrected from Page
            ViewBag.PageSize = result.PageSize;
            ViewBag.OverallTotalAmount = result.OverallTotalAmount;
            ViewBag.CurrentPageTotalAmount = result.CurrentPageTotalAmount;
            ViewBag.Search = search;
            ViewBag.PaymentMethod = paymentMethod;
            ViewBag.Status = status;
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            ViewBag.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

            return View(result.Expenses);
        }
        [HttpGet]
        public IActionResult AddExpense()
        {
            return View(new ExpenseCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> AddExpense(ExpenseCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _financeService.AddExpenseAsync(model);
            TempData["Message"] = "Expense added successfully!";
            return RedirectToAction("Expenses");
        }

        [HttpGet]
        public async Task<IActionResult> EditExpense(int id)
        {
            var vm = await _financeService.GetExpenseEditViewModelAsync(id);
            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> EditExpense(ExpenseEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _financeService.EditExpenseAsync(model);
            if (!result)
            {
                TempData["Message"] = "Failed to update expense.";
                return View(model);
            }
            TempData["Message"] = "Expense updated successfully!";
            return RedirectToAction("Expenses");
        }

        public IActionResult CashFlow()
        {
            // Implement as needed
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ClientSuggestions(string term)
        {
            var clients = await _financeService.SearchClientsAsync(term);
            return Json(clients);
        }

        [HttpGet]
        public async Task<IActionResult> SupplierSuggestions(string term)
        {
            var suppliers = await _financeService.SearchSuppliersAsync(term);
            return Json(suppliers);
        }
    }
}
