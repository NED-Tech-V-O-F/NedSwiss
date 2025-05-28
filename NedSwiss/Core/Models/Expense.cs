using NedSwiss.Core.Enums;
using System;

namespace NedSwiss.Core.Models
{
    public class Expense
    {
        public int Id { get; set; }   // "EXP-0001"
        public string SupplierName { get; set; }
        public DateTime Date { get; set; }
        public string ProductService { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public FinanceStatus Status { get; set; }
        public string? Notes { get; set; }
    }
}
