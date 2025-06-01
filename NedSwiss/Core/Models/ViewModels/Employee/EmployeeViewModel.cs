namespace NedSwiss.Core.Models.ViewModels.Employee
{
    public class EmployeeViewModel
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string? Address { get; set; }

        public string Email { get; set; }
        public string Phone { get; set; }
        public string TasksAssigned { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public string LastUpdate { get; set; }
        public string CompletedTasks { get; set; }
    }
}
