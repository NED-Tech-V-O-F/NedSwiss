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
                Notes = employee.Notes,
                Address = employee.Address
            };

        }


        public async Task<ServiceResultDto> EditEmployeeAsync(EmployeeEditDto dto)
        {
            if (!int.TryParse(dto.EmployeeId, out var empId))
            {
                return ServiceResultDto.Failure("Invalid Employee ID format.");
            }

            // Fetching with Include to ensure ApplicationUser is loaded if it exists
            var employee = await _unitOfWork.Employees.GetQueryable(e => e.Id == empId)
                                                 .Include(e => e.ApplicationUser)
                                                 .FirstOrDefaultAsync();
            if (employee == null)
            {
                return ServiceResultDto.Failure("Employee not found.");
            }

            employee.Name = dto.Name;
            employee.Position = dto.Position;
            employee.Department = dto.Department;
            employee.Notes = dto.Notes;
            employee.Address = dto.Address; // Assuming Address is a property of Employee
            employee.IsActive = dto.Status?.ToLower() == "active";

            if (employee.ApplicationUser != null)
            {
                // Check if email is being changed and if the new email is already taken by another user
                if (!string.Equals(employee.ApplicationUser.Email, dto.Email, StringComparison.OrdinalIgnoreCase))
                {
                    var existingUserWithNewEmail = await _userManager.FindByEmailAsync(dto.Email);
                    if (existingUserWithNewEmail != null && existingUserWithNewEmail.Id != employee.ApplicationUser.Id)
                    {
                        return ServiceResultDto.Failure($"The email '{dto.Email}' is already taken by another user.");
                    }
                    employee.ApplicationUser.Email = dto.Email;
                    employee.ApplicationUser.UserName = dto.Email; // Typically UserName is also the Email
                }

                employee.ApplicationUser.PhoneNumber = dto.Phone;
                employee.ApplicationUser.Name = dto.Name; // Sync name with ApplicationUser

                // If password is provided, update it
                if (!string.IsNullOrWhiteSpace(dto.Password))
                {
                    // It's often better to validate password complexity requirements here
                    // before attempting to reset, or let UserManager handle it.
                    var token = await _userManager.GeneratePasswordResetTokenAsync(employee.ApplicationUser);
                    var passwordResult = await _userManager.ResetPasswordAsync(employee.ApplicationUser, token, dto.Password);
                    if (!passwordResult.Succeeded)
                    {
                        return ServiceResultDto.Failure(passwordResult.Errors.Select(e => e.Description));
                    }
                }
                // Update the ApplicationUser
                var userUpdateResult = await _userManager.UpdateAsync(employee.ApplicationUser);
                if (!userUpdateResult.Succeeded)
                {
                    return ServiceResultDto.Failure(userUpdateResult.Errors.Select(e => e.Description));
                }
            }
            else
            {
                // Handle case where employee exists but ApplicationUser doesn't (should ideally not happen if created correctly)
                // You might log this as an inconsistency.
                // For now, we just update the employee record.
                Console.WriteLine($"Warning: Employee ID {employee.Id} does not have an associated ApplicationUser record to update login details.");
            }

            _unitOfWork.Employees.Update(employee); // This marks the employee entity as modified

            try
            {
                await _unitOfWork.CompleteAsync(); // This saves changes for Employee and potentially ApplicationUser if they share DbContext
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log ex
                return ServiceResultDto.Failure("A concurrency error occurred while saving employee details. The record might have been modified by another user.");
            }
            catch (DbUpdateException ex)
            {
                // Log ex
                return ServiceResultDto.Failure($"An error occurred while saving to the database: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex) // Catch any other unexpected errors
            {
                // Log ex
                return ServiceResultDto.Failure($"An unexpected error occurred: {ex.Message}");
            }

            return ServiceResultDto.Success();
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
