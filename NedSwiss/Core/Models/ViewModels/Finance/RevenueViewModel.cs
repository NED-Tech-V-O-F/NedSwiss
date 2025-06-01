using NedSwiss.Core.Enums;
using System;

namespace NedSwiss.Core.Models.ViewModels.Finance
{
    public class RevenueViewModel
    {
        public int Id { get; set; }
        public string ClientName { get; set; }
        public int? ClientId { get; set; }
        public DateTime Date { get; set; }
        public string ProductService { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public FinanceStatus Status { get; set; }
        public string Notes { get; set; }
    }
}
