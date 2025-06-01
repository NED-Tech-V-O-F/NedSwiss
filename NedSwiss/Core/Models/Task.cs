namespace NedSwiss.Core.Models
{
    public class Task
    {
        public int Id { get; set; }          // "TSK-0001"
        public int? ClientId { get; set; }
        public Client Client { get; set; }          // Navigation property to Client
        public string TaskDescription { get; set; }
        public string Priority { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime? DoneAt { get; set; }
        public string Responsible { get; set; }
        public string TaskStatus { get; set; }
        public string DeadlineStatus { get; set; }
        public decimal TaskPrice { get; set; }
        public string? Comments { get; set; }
        public string? FileUrl { get; set; }
        public string? RequiermentFileUrl { get; set; }
        // employee whose assign the task
        public int? AssignedEmployeeId { get; set; } // Foreign key to Employee
        public Employee AssignedEmployee { get; set; } // Navigation property to Employee

    }
}
