using NedSwiss.Core.Enums;
using System;

namespace NedSwiss.Core.DTOs.Finance
{
    public class ExpenseEditDto
    {
        public int Id { get; set; }
        public string SupplierName { get; set; }
        public DateTime Date { get; set; }
        public string ProductService { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public FinanceStatus Status { get; set; }
        public string Notes { get; set; }
    }
}
