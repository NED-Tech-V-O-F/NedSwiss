namespace NedSwiss.Core.Models.ViewModels.Employee
{
    public class EmployeeCreateViewModel
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string? Address { get; set; }

        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public string? Notes { get; set; }
    }
}
