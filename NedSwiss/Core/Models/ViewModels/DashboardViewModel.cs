namespace NedSwiss.Core.Models.ViewModels
{
    public class RevenueSourceViewModel
    {
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
    }

    public class TopEmployeeViewModel
    {
        public string Name { get; set; }
        public int TasksDone { get; set; }
        public decimal Amount { get; set; }
    }

    public class MonthlyEarningViewModel
    {
        public string Month { get; set; }
        public decimal Amount { get; set; }
    }
    public class DashboardViewModel
    {
        public int ClientCount { get; set; }
        public int EmployeeCount { get; set; }
        public int CompletedTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int UnCompletedTasks { get; set; }
        public decimal TotalRevenues { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetProfit { get; set; }
        public decimal MonthlyEarnings { get; set; }
        public decimal AnnualEarnings { get; set; }
        public int TasksCompletionPercent { get; set; }
        public List<RevenueSourceViewModel> RevenueSources { get; set; }
        public List<TopEmployeeViewModel> TopEmployees { get; set; }
        public List<MonthlyEarningViewModel> MonthlyEarningsChart { get; set; }

    }

}
