using System;

namespace NedSwiss.Core.Models.ViewModels.Finance
{
    public class ExpenseItem
    {
        public DateTime Date { get; set; }
        public string SupplierName { get; set; }
        public decimal Amount { get; set; }
    }
}
