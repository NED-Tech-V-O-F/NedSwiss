using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.Core.Models.ViewModels.Employee;
using NedSwiss.Core.DTOs;
using System.Globalization;
using NedSwiss.Core.Models.ViewModels.Task;

namespace NedSwiss.EF.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmployeeService(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<EmployeePagedResultDto> GetAllEmployeesAsync(int pageIndex, int pageSize, string search, string status)
        {
            // Get queryable with includes
            var query = _unitOfWork.Employees.GetQueryable(null);

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.Name.Contains(search) ||
                    e.Position.Contains(search) ||
                    (e.ApplicationUser != null && e.ApplicationUser.Email.Contains(search)));
            }

            // Apply status filter
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status.ToLower() == "active")
                    query = query.Where(e => e.IsActive);
                else if (status.ToLower() == "inactive")
                    query = query.Where(e => !e.IsActive);
            }

            query = query.Include(e => e.ApplicationUser)
                  .Include(e => e.Tasks);

            var total = await query.CountAsync();
            /*  var clients = await query
                            .OrderByDescending(c => c.Id)
                            .Skip((pageIndex - 1) * pageSize)
                            .Take(pageSize)
                            .Select(c => new ClientDto
                            {
                                Id = c.Id,
                                Name = c.Name,
                                Business = c.Business,
                                Recommendation = c.Recommendation,
                                Services = c.Services,
                                Contact = c.Contact,
                                Notes = c.Notes,
                                Category = c.Category,
                                LastContact = c.LastContact,
                                ContactType = c.ContactType
                            })
                            .ToListAsync();

                        return new ClientPagedResultDto
                        {
                            Clients = clients,
                            TotalCount = total,
                            PageIndex = pageIndex,
                            PageSize = pageSize
                        };*/
            //make same for employees
            var employees = await query
                .OrderByDescending(e => e.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeDTO
                {
                    EmployeeId = e.Id,
                    Name = e.Name,
                    Position = e.Position,
                    Department = e.Department,
                    Email = e.ApplicationUser.Email,
                    Phone = e.ApplicationUser.PhoneNumber,
                    TasksAssigned = e.Tasks.Count(t => t.TaskStatus != "مكتملة").ToString(),
                    Status = e.IsActive ? "Active" : "Inactive",
                    CompletedTasks = e.Tasks.Count(t => t.TaskStatus == "مكتملة").ToString(),
                    LastUpdate = e.CreatedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ,
                    Notes = e.Notes
                })
                .OrderByDescending(e => e.EmployeeId)

                .ToListAsync();

            return new EmployeePagedResultDto
            {
                Employees = employees,
                TotalCount = total,
                PageIndex = pageIndex,
                PageSize = pageSize
            };



        }
        public async Task<EmployeeDTO> GetEmployee(int employeeId)
        {
            var employees = await _unitOfWork.Employees.FindAllWithIncludes<Employee>(
                e => e.Id == employeeId,
                e => e.ApplicationUser,
                e => e.Tasks
            );
            var employee = employees.FirstOrDefault();
            if (employee == null)
                return null;
            return new EmployeeDTO
            {
                EmployeeId = employee.Id,
                Name = employee.Name,
                Position = employee.Position,
                Department = employee.Department,
                Email = employee.ApplicationUser?.Email,
                Phone = employee.ApplicationUser?.PhoneNumber,
                TasksAssigned = employee.Tasks.Count(t => t.TaskStatus != "مكتملة").ToString(),
                Status = employee.IsActive ? "Active" : "Inactive",
                CompletedTasks = employee.Tasks.Count(t => t.TaskStatus == "مكتملة").ToString(),
                LastUpdate = employee.CreatedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Notes = employee.Notes
            };

        }


        public async Task<bool> EditEmployeeAsync(EmployeeEditDto dto)
        {
            if (!int.TryParse(dto.EmployeeId, out var empId))
                return false;

            var employees = await _unitOfWork.Employees.FindAllWithIncludes<Employee>(
                e => e.Id == empId,
                e => e.ApplicationUser
            );
            var employee = employees.FirstOrDefault();
            if (employee == null)
                return false;

            employee.Name = dto.Name;
            employee.Position = dto.Position;
            employee.Department = dto.Department;
            employee.Notes = dto.Notes;
            employee.IsActive = dto.Status?.ToLower() == "active";

            if (employee.ApplicationUser != null)
            {
                employee.ApplicationUser.Email = dto.Email;
                employee.ApplicationUser.UserName = dto.Email;
                employee.ApplicationUser.PhoneNumber = dto.Phone;
                employee.ApplicationUser.Name = dto.Name;

                // If password is provided, update it
                if (!string.IsNullOrWhiteSpace(dto.Password))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(employee.ApplicationUser);
                    var result = await _userManager.ResetPasswordAsync(employee.ApplicationUser, token, dto.Password);
                    if (!result.Succeeded)
                        return false;
                }
            }

            _unitOfWork.Employees.Update(employee);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<EmployeeEarningsDto> GetEmployeeEarningsAsync(string employeeId, DateTime startDate, DateTime endDate)
        {
            if (!int.TryParse(employeeId, out var empId))
                return new EmployeeEarningsDto { Amount = 0, Currency = "USD" };

            var employees = await _unitOfWork.Employees.FindAllWithIncludes<Employee>(
                e => e.Id == empId,
                e => e.Tasks
            );
            var employee = employees.FirstOrDefault();
            if (employee == null)
                return new EmployeeEarningsDto { Amount = 0, Currency = "USD" };

            var earned = employee.Tasks?
                .Where(t =>
                    t.TaskStatus == "مكتملة" &&
                    t.DoneAt >= startDate && t.DoneAt <= endDate 
                )
                .Sum(t =>t.TaskPrice);

            return new EmployeeEarningsDto
            {
                Amount = earned!=null?(decimal)earned:0,
                Currency = "USD"
            };
        }

        public async Task<IEnumerable<EmployeeDropdownItem>> SearchEmployeesByNameAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return new List<EmployeeDropdownItem>();

            var employees = await _unitOfWork.Employees.GetQueryable(null)
                .Where(e => e.Name.Contains(term) && e.IsActive)
                .OrderBy(e => e.Name)
                .Select(e => new EmployeeDropdownItem
                {
                    EmployeeId = e.Id.ToString(),
                    EmployeeName = e.Name
                })
                .Take(10)
                .ToListAsync();

            return employees;
        }

    }
}
