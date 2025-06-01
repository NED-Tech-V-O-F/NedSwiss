using NedSwiss.Core.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace NedSwiss.Core.Models.ViewModels.Finance
{
    public class RevenueCreateViewModel
    {
      

        [Required(ErrorMessage = "Please select a client.")]
        [Display(Name = "Client")]
        public int ClientId { get; set; } // This will be populated by the selection

        // For Autocomplete display and initial binding if validation fails
        [Display(Name = "Client Name")]
        public string? ClientNameSearch { get; set; } // Used for the autocomplete text input

        [Display(Name = "Contact Info (Optional)")]
        public string? ClientContactInfo { get; set; } // Populated by JS after client selection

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