using Microsoft.AspNetCore.Mvc.Rendering;
using NedSwiss.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace NedSwiss.Core.Models.ViewModels.Archive
{
    public class ArchiveRequestViewModel
    {
        [Required(ErrorMessage = "Please select the type of data to export.")]
        [Display(Name = "Data Type")]
        public ExportDataType DataType { get; set; }

        [Required(ErrorMessage = "Please select a start date.")]
        [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today.AddMonths(-1); // Default to one month ago

        [Required(ErrorMessage = "Please select an end date.")]
        [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; } = DateTime.Today; // Default to today

        public IEnumerable<SelectListItem> DataTypes =>
            Enum.GetValues(typeof(ExportDataType))
                .Cast<ExportDataType>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = System.Text.RegularExpressions.Regex.Replace(e.ToString(), "([A-Z])", " $1").Trim() // Add space before caps
                });
    }
}
