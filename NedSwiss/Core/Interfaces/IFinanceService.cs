using System.Collections.Generic;
using System.Threading.Tasks;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.DTOs.Finance;
using NedSwiss.Core.Models.ViewModels.Finance;

namespace NedSwiss.Core.Interfaces
{
    public interface IFinanceService
    {
        Task<bool> DeleteExpenseAsync(int expenseId); // deletedByUserName for auditing (optional)
        Task<bool> DeleteRevenueAsync(int revenueId); // deletedByUserName for auditing (optional)

        Task<ProfitLossViewModel> GetProfitLossAsync();
        Task<RevenuePagedResultDto> GetRevenuesPagedAsync(
                  int page,
                  int pageSize,
                  string search,
                  string paymentMethod,
                  string status,
                  DateTime? fromDate,
                  DateTime? toDate);
        Task AddRevenueAsync(RevenueCreateViewModel model);
        Task<RevenueEditViewModel> GetRevenueEditViewModelAsync(int id);
        Task<bool> EditRevenueAsync(RevenueEditViewModel model);

        // Updated for Expenses
        Task<ExpensePagedResultDto> GetExpensesPagedAsync(
            int page,
            int pageSize,
            string search,
            string paymentMethod,
            string status,
            DateTime? fromDate,
            DateTime? toDate);
        Task AddExpenseAsync(ExpenseCreateViewModel model);
        Task<ExpenseEditViewModel> GetExpenseEditViewModelAsync(int id);
        Task<bool> EditExpenseAsync(ExpenseEditViewModel model);

        // For autocomplete
        Task<IEnumerable<string>> SearchClientsAsync(string term);
        Task<IEnumerable<string>> SearchSuppliersAsync(string term);
        Task<FinanceDashboardStatsViewModel> GetDashboardStatsAsync();

    }
}
