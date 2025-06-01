using Microsoft.AspNetCore.Http;
using NedSwiss.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace NedSwiss.Core.Models.ViewModels.Task
{
    public class TaskCreateViewModel
    {
        public TaskCreateViewModel()
        {
            // THIS IS THE KEY: Initialize Deadline to today's date
            this.Deadline = DateTime.Today;
        }
        public int ClientId { get; set; }
        public int EmployeeId { get; set; }
        public string ClientName { get; set; }
        public string ContactInfo { get; set; }
        public string TaskDescription { get; set; }
        public Priority Priority { get; set; }
        [Required(ErrorMessage = "Deadline is required.")]
        [DataType(DataType.Date)] // Ensures proper formatting and validation for date
        public DateTime Deadline { get; set; }
        public string Responsible { get; set; }
        public Enums.TaskStatus TaskStatus { get; set; }
        // DeadlineStatus is not shown in Add
        public decimal TaskPrice { get; set; }
        public IFormFile? RequiermentFile { get; set; }
        public string? Comments { get; set; }
        // For autocomplete
        public List<ClientDropdownItem>? Clients { get; set; }
        public List<EmployeeDropdownItem>? Employees { get; set; }
    }

    public class ClientDropdownItem
    {
        public string ClientId { get; set; }
        public string ClientName { get; set; }
        public string ContactInfo { get; set; }
    } 
    public class EmployeeDropdownItem
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
    }
}
