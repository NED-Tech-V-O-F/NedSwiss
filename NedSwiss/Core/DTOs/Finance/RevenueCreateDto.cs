using NedSwiss.Core.Enums;
using System;

namespace NedSwiss.Core.DTOs.Finance
{
    public class RevenueCreateDto
    {
        public int ClientId { get; set; } // Changed from ClientName string
        public DateTime Date { get; set; }
        public string ProductService { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public FinanceStatus Status { get; set; }
        public string Notes { get; set; }
    }
}
