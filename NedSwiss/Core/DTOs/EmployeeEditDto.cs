namespace NedSwiss.Core.DTOs
{
    public class EmployeeEditDto
    {
        public string EmployeeId { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string? Address { get; set; }

        public string Email { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; } // "Active" or "Suspended"
        public string? Notes { get; set; }
        public string Password { get; set; } // Optional: only set if admin wants to change password
    }
}
