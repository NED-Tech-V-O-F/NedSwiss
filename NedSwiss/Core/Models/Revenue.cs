using NedSwiss.Core.Enums;
using System;

namespace NedSwiss.Core.Models
{
    public class Revenue
    {
        public int Id { get; set; }   // "INV-0001"

        public int? ClientId { get; set; }
        public Client Client { get; set; }
        public DateTime Date { get; set; }
        public string ProductService { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public FinanceStatus Status { get; set; }
        public string? Notes { get; set; }
    }
}
