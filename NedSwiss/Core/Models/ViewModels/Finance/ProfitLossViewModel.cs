using System;
using System.Collections.Generic;

namespace NedSwiss.Core.Models.ViewModels.Finance
{
    public class ProfitLossViewModel
    {
        public decimal TotalRevenues { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Profit { get; set; }
        public List<RevenueItem> Revenues { get; set; }
        public List<ExpenseItem> Expenses { get; set; }
    }
}
