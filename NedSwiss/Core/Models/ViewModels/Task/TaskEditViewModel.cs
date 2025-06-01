using Microsoft.AspNetCore.Http;
using NedSwiss.Core.Enums;

namespace NedSwiss.Core.Models.ViewModels.Task
{
    public class TaskEditViewModel
    {
        public string TaskId { get; set; }
        public string ClientId { get; set; }
        public string ResponsibleId { get; set; }
        public string ClientName { get; set; }
        public string ContactInfo { get; set; }
        public string TaskDescription { get; set; }
        public Priority Priority { get; set; }
        public DateTime Deadline { get; set; }
        public string Responsible { get; set; }
        public Enums.TaskStatus TaskStatus { get; set; }
        public DeadlineStatus DeadlineStatus { get; set; }
        public decimal TaskPrice { get; set; }
        public IFormFile? TaskFile { get; set; }
        public IFormFile? RequiermentFile { get; set; }

        public string? Comments { get; set; }
        public bool IsAdmin { get; set; }
    }
}
