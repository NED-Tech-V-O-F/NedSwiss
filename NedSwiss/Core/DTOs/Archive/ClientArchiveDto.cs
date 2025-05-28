namespace NedSwiss.Core.DTOs.Archive
{
    public class ClientArchiveDto
    {
        public string FormattedId { get; set; } // NS-0001
        public string Name { get; set; }
        public string Business { get; set; }
        public string Recommendation { get; set; }
        public string Services { get; set; }
        public string Contact { get; set; }
        public string Category { get; set; }
        public string LastContact { get; set; }
        public string ContactType { get; set; }
        public string Notes { get; set; }
        public string CreatedAt { get; set; } // Formatted Date
    }
    public class EmployeeArchiveDto
    {
        public string FormattedId { get; set; } // EMP-0001
        public string Name { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string Email { get; set; } // Assuming from ApplicationUser
        public string IsActive { get; set; }
        public string Notes { get; set; }
        public string CreatedAt { get; set; } // Formatted Date
    }
    public class RevenueArchiveDto
    {
        public string FormattedId { get; set; } // REV-0001
        public string ClientName { get; set; }
        public string Date { get; set; } // Formatted Date
        public string ProductService { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }
    public class ExpenseArchiveDto
    {
        public string FormattedId { get; set; } // EXP-0001
        public string SupplierName { get; set; }
        public string Date { get; set; } // Formatted Date
        public string ProductService { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }
    public class TaskArchiveDto
    {
        public string FormattedId { get; set; } // TSK-0001
        public string ClientName { get; set; }
        public string TaskDescription { get; set; }
        public string Priority { get; set; }
        public string Deadline { get; set; } // Formatted Date
        public string DoneAt { get; set; } // Formatted Date (if applicable)
        public string Responsible { get; set; } // Employee Name
        public string TaskStatus { get; set; }
        public string DeadlineStatus { get; set; }
        public decimal TaskPrice { get; set; }
        public string Comments { get; set; }
    }
}
