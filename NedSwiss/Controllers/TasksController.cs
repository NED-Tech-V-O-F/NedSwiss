using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using NedSwiss.Core.Models.ViewModels.Task;
using NedSwiss.Core.Enums;
using NedSwiss.Core.Interfaces;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using System;
using NedSwiss.Core.Models;

namespace NedSwiss.Controllers
{
    public class TasksController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly IClientService _clientService;
        private readonly IEmployeeService _employeeService;
        private readonly IFileService _fileService;
        private readonly IUnitOfWork _unitOfWork;

        public TasksController(
            ITaskService taskService,
            IClientService clientService,
            IEmployeeService employeeService,
            IFileService fileService,
            IUnitOfWork unitOfWork)
        {
            _taskService = taskService;
            _clientService = clientService;
            _employeeService = employeeService;
            _fileService = fileService;
            _unitOfWork = unitOfWork;
        }

        // Helper to check admin role from session
        private bool IsAdmin()
        {
            var roles = HttpContext.Session.GetString("employee_roles") ?? "";
            return roles.Split(',', StringSplitOptions.RemoveEmptyEntries).Contains("Admin");
        }

        // Helper to get employee name from session
        private string GetEmployeeName()
        {
            return HttpContext.Session.GetString("employee_name") ?? "";
        }

        // In TasksController.cs

        // GET: /Tasks/ViewTask/5 (or /Tasks/ViewTask?id=5)
        public async Task<IActionResult> ViewTask(string id) // Changed from taskId to id for convention if using route like /Tasks/ViewTask/{id}
        {
            if (!int.TryParse(id, out var taskIdInt))
            {
                return NotFound("Invalid task ID format.");
            }

            // Get current user details for conditional logic
            var isAdmin = IsAdmin(); // Your helper method
            var currentEmployeeName = GetEmployeeName(); // Your helper method

            // Fetch the TaskViewModel. The service method should handle conditional data.
            // We need a service method that can fetch a single TaskViewModel
            // similar to how GetTasksPagedAsync populates its DTOs/ViewModels,
            // including conditional FileUrl and TaskPrice.
            var taskViewModel = await _taskService.GetTaskDetailsViewModelAsync(taskIdInt, isAdmin, currentEmployeeName);
            // You'll need to create GetTaskDetailsViewModelAsync in ITaskService and TaskService

            if (taskViewModel == null)
            {
                return NotFound("Task not found or you do not have permission to view certain details.");
            }

            return View(taskViewModel);
        }
        // GET: /Tasks
        // GET: /Tasks
        public async Task<IActionResult> Index(string search = "", string priority = "", string status = "", int page = 1, int pageSize = 10)
        {
            var isAdmin = IsAdmin();
            var employeeName = GetEmployeeName();

            // The view sends "InProgress" for "In Progress" status due to Replace(" ", "")
            // Ensure service layer handles this or normalize here if necessary.
            // For now, passing it as is.
            var pagedResult = await _taskService.GetTasksPagedAsync(search, priority, status, isAdmin, employeeName, page, pageSize);

            var taskViewModels = pagedResult.Tasks.Select(dto => new TaskViewModel
            {
                TaskId = dto.Id.ToString(),
                ClientId = dto.ClientId?.ToString(),
                ClientName = dto.ClientName,
                ContactInfo = dto.ClientContactInfo,
                TaskDescription = dto.TaskDescription,
                Priority = Enum.TryParse<Priority>(dto.Priority, true, out var pEnum) ? pEnum : default, // Or a default Priority
                Deadline = dto.Deadline,
                Responsible = dto.Responsible,
                TaskStatus = Enum.TryParse<Core.Enums.TaskStatus>(dto.TaskStatus, true, out var tsEnum) ? tsEnum : default,
                DeadlineStatus = Enum.TryParse<DeadlineStatus>(dto.DeadlineStatus, true, out var dsEnum) ? dsEnum : default,
                TaskPrice = dto.TaskPrice,
                Comments = dto.Comments,
                FileUrl = dto.FileUrl,
                IsDone = ( dto.TaskStatus == Core.Enums.TaskStatus.مكتملة.ToString()), // Match your "Completed" string
                DoneAt = dto.DoneAt,
                CanEdit=dto.CanEdit,
                RequiermentFileUrl = dto.RequiermentFileUrl
            }).ToList();

            ViewBag.TotalCount = pagedResult.TotalCount;
            ViewBag.PageIndex = pagedResult.PageIndex;
            ViewBag.PageSize = pagedResult.PageSize;
            ViewBag.Search = search;
            ViewBag.Priority = priority; // Pass back the string filter value
            ViewBag.Status = status;     // Pass back the string filter value
            // Calculate TotalPages for the view
            ViewBag.TotalPages = (int)Math.Ceiling((double)pagedResult.TotalCount / pagedResult.PageSize);


            return View(taskViewModels);
        }
        // GET: /Tasks/AddTask
        public async Task<IActionResult> AddTask()
        {
            if (!IsAdmin())
                return Forbid();

            var model = new TaskCreateViewModel
            {
                Clients = new List<ClientDropdownItem>(), // Autocomplete will handle
                Employees = new List<EmployeeDropdownItem>(), // Autocomplete will handle,
                Deadline = DateTime.Today // Initialize to today's date

            };
            return View(model);
        }

        // POST: /Tasks/AddTask
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTask(TaskCreateViewModel model)
        {
            if (!IsAdmin())
                return Forbid();

            if (!ModelState.IsValid)
                return View(model);

            string fileUrl = null;
            if (model.RequiermentFile != null)
            {
                fileUrl = await _fileService.SaveFileAsync(model.RequiermentFile, "uploads/requierments");
            }

            await _taskService.AddTaskAsync(model, fileUrl);

            TempData["Message"] = "Task added successfully!";
            return RedirectToAction("Index");
        }

        // GET: /Tasks/EditTask?taskId=123
        public async Task<IActionResult> EditTask(string taskId)
        {
            if (!int.TryParse(taskId, out var id))
                return NotFound();

            var isAdmin = IsAdmin();
            var employeeName = GetEmployeeName();

            var task = await _taskService.GetTaskEditViewModelAsync(id, isAdmin, employeeName);
            if (task == null)
                return NotFound();

            return View(task);
        }

        // POST: /Tasks/EditTask
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTask(TaskEditViewModel model)
        {
            var isAdmin = IsAdmin();
            var employeeName = GetEmployeeName();

            if (!ModelState.IsValid)
                return View(model);

            string fileUrl = null;
            string RequiermentUrl = null;
            // Check if the file is provided and save it
            if (model.TaskFile != null)
            {
                var t=await _taskService.GetTask(int.Parse(model.TaskId));
                if(t.FileUrl != null)
                {
                    // Delete the old file if it exists
                    _fileService.DeleteFile(t.FileUrl);
                }
                fileUrl = await _fileService.SaveFileAsync(model.TaskFile, "uploads/tasks");
            }

            if (model.RequiermentFile != null)
            {
                var t = await _taskService.GetTask(int.Parse(model.TaskId));
                if (t.RequiermentFileUrl != null)
                {
                    // Delete the old file if it exists
                    _fileService.DeleteFile(t.RequiermentFileUrl);
                }
                RequiermentUrl = await _fileService.SaveFileAsync(model.RequiermentFile, "uploads/requierments");
            }

            var result = await _taskService.EditTaskAsync(model, isAdmin, employeeName, fileUrl,RequiermentUrl);

            if (!result)
            {
                TempData["Message"] = "You are not authorized to edit this task or an error occurred.";
                return View(model);
            }

            TempData["Message"] = "Task updated successfully!";
            return RedirectToAction("Index");
        }

      

        // GET: /Tasks/ClientSuggestions?term=abc
        [HttpGet]
        public async Task<IActionResult> ClientSuggestions(string term)
        {
            var clients = await _clientService.SearchClientsByNameAsync(term);
            var items = clients.Select(c => new ClientDropdownItem
            {
                ClientId = c.Id.ToString(),
                ClientName = c.Name,
                ContactInfo = c.Contact
            }).ToList();
            return PartialView("_ClientAutocomplete", items);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        // [Authorize(Roles = "Admin")] // Ensure only admins can delete
        public async Task<IActionResult> DeleteTask(string id) // Renamed from taskId to id to match route value
        {
            if (IsAdmin() == false) // Re-check admin status or use [Authorize]
            {
                TempData["Message"] = "You are not authorized to perform this action.";
                TempData["MessageType"] = "alert-danger"; // For styling the alert
                return RedirectToAction(nameof(Index));
            }

            if (!int.TryParse(id, out var taskIdInt))
            {
                TempData["Message"] = "Invalid Task ID.";
                TempData["MessageType"] = "alert-danger";
                return RedirectToAction(nameof(Index));
            }

         
            var result = await _taskService.DeleteTaskAsync(taskIdInt);

            if (result)
            {
                TempData["Message"] = $"Task (ID: {id}) has been deleted successfully.";
                TempData["MessageType"] = "alert-success";
            }
            else
            {
                TempData["Message"] = $"Error: Could not delete task (ID: {id}). It might not exist or an error occurred.";
                TempData["MessageType"] = "alert-danger";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Tasks/EmployeeSuggestions?term=abc
        [HttpGet]
        public async Task<IActionResult> EmployeeSuggestions(string term)
        {
            var emps = await _employeeService.SearchEmployeesByNameAsync(term);
            return PartialView("_EmployeeAutocomplete", emps);
        }

        // GET: /Tasks/DownloadFile?taskId=123
        [HttpGet]
        public async Task<IActionResult> DownloadFile(int taskId)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task == null || string.IsNullOrEmpty(task.FileUrl))
                return NotFound();

            // Only allow download if task is completed
            if (task.TaskStatus != Core.Enums.TaskStatus.مكتملة.ToString())
                return Forbid();

            var filePath = task.FileUrl.TrimStart('/');
            var absolutePath = System.IO.Path.Combine(_fileService is Microsoft.AspNetCore.Hosting.IWebHostEnvironment env ? env.WebRootPath : "wwwroot", filePath.Replace('/', System.IO.Path.DirectorySeparatorChar));
            if (!System.IO.File.Exists(absolutePath))
                return NotFound();

            var fileName = System.IO.Path.GetFileName(absolutePath);
            var contentType = "application/octet-stream";
            var fileBytes = await System.IO.File.ReadAllBytesAsync(absolutePath);
            return File(fileBytes, contentType, fileName);
        }
    }
}
