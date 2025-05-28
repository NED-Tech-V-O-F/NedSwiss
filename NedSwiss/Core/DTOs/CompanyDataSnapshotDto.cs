namespace NedSwiss.Core.DTOs
{
    public class CompanyDataSnapshotDto
    {
        // Company Info from Configuration
        public string CompanyName { get; set; }
        public string Vision { get; set; }
        public string Mission { get; set; }
        public string CoreValues { get; set; }
        public string Services { get; set; }
        public string TargetMarket { get; set; }
        public string NumberOfEmployees { get; set; } // Or int if you parse it
        public string Location { get; set; }
        public string Goals { get; set; }

        // Counts from database (as before)
        public int TotalClients { get; set; }
        public int TotalTasks { get; set; }
        public int TotalRevenues { get; set; }
        public int TotalExpenses { get; set; }

        // Summary financial data (as before)
        public decimal CurrentMonthRevenue { get; set; }
        public decimal CurrentMonthExpenses { get; set; }
    }
}
