using NedSwiss.Core.Enums;

namespace NedSwiss.Core.Models.ViewModels.Task
{
    public class TaskViewModel
    {
        public string TaskId { get; set; }
        public string ClientId { get; set; } // Added for consistency if needed
        public string ClientName { get; set; }
        public string ContactInfo { get; set; } // From Client
        public string TaskDescription { get; set; }
        public Priority Priority { get; set; }
        public DateTime Deadline { get; set; }
        public string Responsible { get; set; } // Employee Name
        public Enums.TaskStatus TaskStatus { get; set; }
        public DeadlineStatus DeadlineStatus { get; set; }
        public decimal? TaskPrice { get; set; }
        public string Comments { get; set; }
        public string FileUrl { get; set; }
        public string RequiermentFileUrl { get; set; }
        public bool IsDone { get; set; } // Derived from TaskStatus
        public DateTime? DoneAt { get; set; } // When the task was marked as done

        public bool CanEdit { get; set; } // New property

    }
}
