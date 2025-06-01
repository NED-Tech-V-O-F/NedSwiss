using NedSwiss.Core.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace NedSwiss.Core.Models.ViewModels.Finance
{
    public class RevenueEditViewModel
    {
        public int Id { get; set; }

        public int ClientId { get; set; } // Hidden field, value comes from DB

        [Display(Name = "Client Name")]
        public string ClientName { get; set; } // Readonly display, value comes from DB

        // Optional: If you want to show contact info on edit page
        // public string ClientContactInfo { get; set; }


        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Product/Service description is required.")]
        [Display(Name = "Product/Service")]
        public string ProductService { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Please select a payment method.")]
        [Display(Name = "Payment Method")]
        public PaymentMethod PaymentMethod { get; set; }

        [Required(ErrorMessage = "Please select a status.")]
        public FinanceStatus Status { get; set; }
        public string? Notes { get; set; }
    }
}