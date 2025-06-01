namespace NedSwiss.Core.Models
{
    public class Employee
    {
        public int Id { get; set; }      // "EMP-0001"
        public string Name { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; } = true; // Default to true
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<Core.Models.Task> Tasks { get; set; } = new List<Core.Models.Task>();



        // Foreign key to ApplicationUser
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

    }
}
