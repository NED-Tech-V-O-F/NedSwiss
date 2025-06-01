using NedSwiss.Core.Enums;

namespace NedSwiss.Core.DTOs
{
    public class TaskDto
    {
        public int Id { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; } // Denormalized for easy display
        public string ClientContactInfo { get; set; } // Denormalized
        public string TaskDescription { get; set; }
        public string Priority { get; set; } // Stored as string in DB
        public DateTime Deadline { get; set; }
        public string Responsible { get; set; } // Employee Name
        public int? AssignedEmployeeId { get; set; }
        public string TaskStatus { get; set; } // Stored as string in DB
        public string DeadlineStatus { get; set; } // Stored as string in DB
        public decimal? TaskPrice { get; set; }
        public string Comments { get; set; }
        public string FileUrl { get; set; }
        public string RequiermentFileUrl { get; set; }
        public DateTime? DoneAt { get; set; }

        public bool CanEdit { get; set; }
    }
}
