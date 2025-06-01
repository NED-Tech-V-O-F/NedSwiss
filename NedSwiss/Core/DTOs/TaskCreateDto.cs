using NedSwiss.Core.Enums;

namespace NedSwiss.Core.DTOs
{
    public class TaskCreateDto
    {
        public int ClientId { get; set; }
        public string TaskDescription { get; set; }
        public Priority Priority { get; set; }
        public string Deadline { get; set; }
        public string Responsible { get; set; }
        public Enums.TaskStatus TaskStatus { get; set; }
        public decimal? TaskPrice { get; set; }
        public string FileUrl { get; set; }
        public string? Comments { get; set; }
    }
}
