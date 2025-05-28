namespace NedSwiss.Core.DTOs
{
    public class RevenueSourceDto
    {
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
    }

    public class TopEmployeeDto
    {
        public string Name { get; set; }
        public int TasksDone { get; set; }
        public decimal Amount { get; set; }
    }
    public class MonthlyEarningDto
    {
        public string Month { get; set; }
        public decimal Amount { get; set; }
    }

    public class DashboardDto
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
        public List<RevenueSourceDto> RevenueSources { get; set; } = new List<RevenueSourceDto>();
        public List<TopEmployeeDto> TopEmployees { get; set; } = new List<TopEmployeeDto>();
        public List<MonthlyEarningDto> Earnings { get; set; } = new List<MonthlyEarningDto>();

    }

}
