using System;

namespace NedSwiss.Core.Models.ViewModels.Finance
{
    public class RevenueItem
    {
        public DateTime Date { get; set; }
        public string ClientName { get; set; }
        public decimal Amount { get; set; }
    }
}
