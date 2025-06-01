using Microsoft.AspNetCore.Mvc;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models.ViewModels.Employee;
using NedSwiss.Core.DTOs;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using NedSwiss.Core.Enums;
using NedSwiss.Core.Models.ViewModels.Client;
using NedSwiss.EF.Services;

namespace NedSwiss.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IAuthService _authService;

        public EmployeeController(IEmployeeService employeeService, IAuthService authService)
        {
            _employeeService = employeeService;
            _authService = authService;
        }
        private bool IsAdmin()
        {
            var roles = HttpContext.Session.GetString("employee_roles") ?? "";
            return roles.Split(',', StringSplitOptions.RemoveEmptyEntries).Contains("Admin");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        // [Authorize(Roles = "Admin")] // Ensure only admins can delete
        public async Task<IActionResult> DeleteEmployee(string id) // Renamed from taskId to id to match route value
        {
            if (IsAdmin() == false) // Re-check admin status or use [Authorize]
            {
                TempData["Message"] = "You are not authorized to perform this action.";
                TempData["MessageType"] = "alert-danger"; // For styling the alert
                return RedirectToAction(nameof(Index));
            }

            if (!int.TryParse(id, out var taskIdInt))
            {
                TempData["Message"] = "Invalid Employee ID.";
                TempData["MessageType"] = "alert-danger";
                return RedirectToAction(nameof(Index));
            }


            var result = await _authService.DeleteEmployeeAsync(taskIdInt);

            if (result)
            {
                TempData["Message"] = $"Employee (ID: {id}) has been deleted successfully.";
                TempData["MessageType"] = "alert-success";
            }
            else
            {
                TempData["Message"] = $"Error: Could not delete Employee (ID: {id}). It might not exist or an error occurred.";
                TempData["MessageType"] = "alert-danger";
            }
            return RedirectToAction(nameof(Employees));
        }

        // GET: /Employee/Employees
        public async Task<IActionResult> Employees(int page = 1, int pageSize = 10, string search = "", string Status = "")
        {
            var result = await _employeeService.GetAllEmployeesAsync(page, pageSize, search, Status);
            var vms = result.Employees.Select(c => new EmployeeViewModel
            {
                EmployeeId = c.EmployeeId,
                Name = c.Name,
                Position = c.Position,
                Department = c.Department,
                Email = c.Email,
                Phone = c.Phone,
                TasksAssigned = c.TasksAssigned.ToString(),
                Status = c.Status,
                CompletedTasks = c.CompletedTasks.ToString(),
                LastUpdate = c.LastUpdate,
                Notes = c.Notes
            }).ToList();
           

            ViewBag.TotalCount = result.TotalCount;
            ViewBag.PageIndex = result.PageIndex;
            ViewBag.PageSize = result.PageSize;
            ViewBag.Search = search;
            ViewBag.Status = Status; // now int as string
            return View(vms);
        }

       

        // GET: /Employee/AddEmployee
        [HttpGet]
        public IActionResult AddEmployee()
        {
            return View(new EmployeeCreateViewModel());
        }

        // POST: /Employee/AddEmployee
        [HttpPost]
        public async Task<IActionResult> AddEmployee(EmployeeCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Use the password from the view model
            var result = await _authService.RegisterEmployeeAsync(
                model.Name, model.Position, model.Department, model.Email, model.Password, model.Phone,model.Address,model.Notes);

            if (!result.IsAuthenticated)
            {
                ModelState.AddModelError(string.Empty, result.Message ?? "Failed to add employee.");
                return View(model);
            }

            return RedirectToAction("Employees");
        }

        // GET: /Employee/EditEmployee?employeeId={employeeId}
        [HttpGet]
        public async Task<IActionResult> EditEmployee(string employeeId)
        {
            var employee = await _employeeService.GetEmployee(int.Parse(employeeId));
            if (employee == null)
                return NotFound();

            var vm = new EmployeeEditViewModel
            {
                EmployeeId = employee.EmployeeId.ToString(),
                Name = employee.Name,
                Position = employee.Position,
                Department = employee.Department,
                Email = employee.Email,
                Phone = employee.Phone,
                Status = employee.Status,
                Notes = employee.Notes,
                Address = employee.Address,
                Password = string.Empty // Password is not shown for security
            };
            return View(vm);
        }

        // POST: /Employee/EditEmployee
        [HttpPost]
        [ValidateAntiForgeryToken] // Don't forget this
        public async Task<IActionResult> EditEmployee(EmployeeEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate any necessary ViewData for dropdowns if you have them on the edit page
                return View(model);
            }

            var dto = new EmployeeEditDto
            {
                EmployeeId = model.EmployeeId,
                Name = model.Name,
                Position = model.Position,
                Department = model.Department,
                Email = model.Email,
                Phone = model.Phone,
                Status = model.Status,
                Notes = model.Notes,
                Address =  model.Address,
                Password = model.Password
            };

            var result = await _employeeService.EditEmployeeAsync(dto);

            if (!result.Succeeded)
            {
                if (result.Errors.Any())
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error); // Add each error as a model-level error
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "An unknown error occurred while updating the employee.");
                }
                // Repopulate any necessary ViewData for dropdowns
                return View(model);
            }

            TempData["Message"] = "Employee updated successfully!"; // For success message after redirect
            TempData["MessageType"] = "alert-success";
            return RedirectToAction("Employees");
        }

        // GET: /Employee/ViewEmployee?employeeId={employeeId}
        [HttpGet]
        public async Task<IActionResult> ViewEmployee(string employeeId)
        {
            var employee = await _employeeService.GetEmployee(int.Parse(employeeId));
            if (employee == null)
                return NotFound();
            var vm = new EmployeeViewModel
            {
                EmployeeId = employee.EmployeeId,
                Name = employee.Name,
                Position = employee.Position,
                Department = employee.Department,
                Email = employee.Email,
                Phone = employee.Phone,
                TasksAssigned = employee.TasksAssigned.ToString(),
                Status = employee.Status,
                CompletedTasks = employee.CompletedTasks.ToString(),
                LastUpdate = employee.LastUpdate,
                Address = employee.Address,
                Notes = employee.Notes
            };

            return View(vm);
        }

        // GET: /Employee/GetEmployeeEarnings?employeeId={employeeId}&startDate=yyyy-MM-dd&endDate=yyyy-MM-dd
        [HttpGet]
        public async Task<IActionResult> GetEmployeeEarnings(string employeeId, DateTime? startDate, DateTime? endDate)
        {
            if (!startDate.HasValue || !endDate.HasValue)
                return PartialView("_EmployeeEarningsBox", new Core.DTOs.EmployeeEarningsDto { Amount = 0, Currency = "USD" });

            var earnings = await _employeeService.GetEmployeeEarningsAsync(employeeId, startDate.Value, endDate.Value);
            return PartialView("_EmployeeEarningsBox", earnings);
        }
    }
}
