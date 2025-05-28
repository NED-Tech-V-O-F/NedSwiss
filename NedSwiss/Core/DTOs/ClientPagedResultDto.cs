using NedSwiss.Core.Models.ViewModels.Finance;
using System.Collections.Generic;

namespace NedSwiss.Core.DTOs
{
    public class ClientPagedResultDto
    {
        public IEnumerable<ClientDto> Clients { get; set; }
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
    public class EmployeePagedResultDto
    {
        public IEnumerable<EmployeeDTO> Employees { get; set; }
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
    public class TaskPagedResultDto
    {
        public IEnumerable<TaskDto> Tasks { get; set; }
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
    public class RevenuePagedResultDto
    {
        public IEnumerable<RevenueViewModel> Revenues { get; set; } // Or IEnumerable<RevenueDataDto>
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public decimal OverallTotalAmount { get; set; } // Sum of amounts for all filtered items
        public decimal CurrentPageTotalAmount { get; set; } // Sum of amounts for the current page
    }
    public class ExpensePagedResultDto
    {
        public IEnumerable<ExpenseViewModel> Expenses { get; set; } // Or IEnumerable<ExpenseDataDto>
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public decimal OverallTotalAmount { get; set; }
        public decimal CurrentPageTotalAmount { get; set; }
    }
}
