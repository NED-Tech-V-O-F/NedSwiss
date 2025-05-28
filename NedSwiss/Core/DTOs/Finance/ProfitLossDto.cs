using System;
using System.Collections.Generic;

namespace NedSwiss.Core.DTOs.Finance
{
    public class ProfitLossDto
    {
        public decimal TotalRevenues { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Profit { get; set; }
        public List<RevenueItemDto> Revenues { get; set; }
        public List<ExpenseItemDto> Expenses { get; set; }
    }

    public class RevenueItemDto
    {
        public DateTime Date { get; set; }
        public string ClientName { get; set; }
        public decimal Amount { get; set; }
    }

    public class ExpenseItemDto
    {
        public DateTime Date { get; set; }
        public string SupplierName { get; set; }
        public decimal Amount { get; set; }
    }
}
