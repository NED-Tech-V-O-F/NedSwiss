using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Models.ViewModels.Employee;
using NedSwiss.Core.Models.ViewModels.Task;

namespace NedSwiss.Core.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeePagedResultDto> GetAllEmployeesAsync(int pageIndex, int pageSize, string search, string status);
        Task<EmployeeDTO> GetEmployee(int employeeId);
        Task<ServiceResultDto> EditEmployeeAsync(EmployeeEditDto dto);
        Task<EmployeeEarningsDto> GetEmployeeEarningsAsync(string employeeId, DateTime startDate, DateTime endDate);

        Task<IEnumerable<EmployeeDropdownItem>> SearchEmployeesByNameAsync(string term);
    }
}
