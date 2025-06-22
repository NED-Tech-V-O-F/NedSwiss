using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Enums;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.Core.Models.ViewModels.Task;

namespace NedSwiss.EF.Services
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMailingService _mailingService; // Added
        private readonly IEmployeeService _employeeService; // Added
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor; // For getting scheme and host
        private readonly IUrlHelperFactory _urlHelperFactory;     // For generating action URLs

        public TaskService(IUnitOfWork unitOfWork, IMailingService mailingService, IEmployeeService employeeService, IHttpContextAccessor httpContextAccessor, IUrlHelperFactory urlHelperFactory, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _mailingService = mailingService;
            _employeeService = employeeService;
            _httpContextAccessor = httpContextAccessor;
            _urlHelperFactory = urlHelperFactory;
            _webHostEnvironment = webHostEnvironment;
        }
        public async Task<NedSwiss.Core.Models.Task> GetTask(int Id)
        {
            return await _unitOfWork.Tasks.GetByIdAsync(Id);
        }
        // In TaskService.cs
        // In TaskService.cs
        public async Task<TaskViewModel> GetTaskDetailsViewModelAsync(int taskId, bool isAdmin, string currentEmployeeName)
        {
            var task = await _unitOfWork.Tasks.GetQueryable(t => t.Id == taskId) // Removed !t.IsDeleted as Task model doesn't have it
                .Include(t => t.Client)
                .Include(t => t.AssignedEmployee)
                .FirstOrDefaultAsync();

            if (task == null) return null;

            bool isTaskOwner = task.Responsible == currentEmployeeName ||
                               (task.AssignedEmployee != null && task.AssignedEmployee.Name == currentEmployeeName);

            // Use the enum directly for comparison, not its string representation unless that's how it's stored
            // Assuming task.TaskStatus is stored as a string that matches the enum member names (e.g., "مكتملة")
            bool isTaskCompleted = task.TaskStatus == NedSwiss.Core.Enums.TaskStatus.مكتملة.ToString();
            // If task.TaskStatus is stored as an int (1, 2, 3), then:
            // bool isTaskCompleted = Enum.TryParse<NedSwiss.Core.Enums.TaskStatus>(task.TaskStatus, out var statusEnum) && 
            //                        statusEnum == NedSwiss.Core.Enums.TaskStatus.مكتملة;


            // Correctly try to parse enums
            Enum.TryParse<Priority>(task.Priority, true, out var pEnumResult);
            Enum.TryParse<NedSwiss.Core.Enums.TaskStatus>(task.TaskStatus, true, out var tsEnumResult); // Use true for ignoreCase
            Enum.TryParse<DeadlineStatus>(task.DeadlineStatus, true, out var dsEnumResult);


            return new TaskViewModel
            {
                TaskId = task.Id.ToString(),
                ClientId = task.ClientId?.ToString(), // Populate ClientId
                ClientName = task.Client?.Name ?? "N/A",
                ContactInfo = task.Client?.Contact ?? "N/A",
                TaskDescription = task.TaskDescription,
                Priority = pEnumResult, // Use the parsed enum
                Deadline = task.Deadline,
                Responsible = task.Responsible,
                TaskStatus = tsEnumResult, // Use the parsed enum
                DeadlineStatus = dsEnumResult, // Use the parsed enum
                TaskPrice = (isAdmin || isTaskOwner) ? task.TaskPrice : (decimal?)null, // Keep as nullable decimal
                Comments = task.Comments,
                FileUrl = (isAdmin || isTaskOwner) ? task.FileUrl : null,
                 RequiermentFileUrl = (isAdmin || isTaskOwner) ? task.RequiermentFileUrl : null, // If you have this in Task entity
                DoneAt = task.DoneAt,
                IsDone = isTaskCompleted,
                CanEdit = isAdmin ? !isTaskCompleted : (isTaskOwner && !isTaskCompleted)
            };
        }
        public async Task<TaskPagedResultDto> GetTasksPagedAsync(
          string search,
          string priorityFilter,
          string statusFilter,
          bool isAdmin,          // Still needed for logic within Select
          string employeeName,   // Still needed for logic within Select
          int pageIndex,
          int pageSize)
        {
            var query = _unitOfWork.Tasks.GetQueryable(null); // Assuming soft delete
              

            // REMOVED: Role-based pre-filtering of tasks. Everyone sees all tasks now.
            // if (!isAdmin)
            // {
            //    query = query.Where(t => t.Responsible == employeeName || (t.AssignedEmployee != null && t.AssignedEmployee.Name == employeeName));
            // }

            // Search filter (applies to all tasks seen)
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(t =>
                    t.TaskDescription.Contains(search) ||
                    (t.Responsible != null && t.Responsible.Contains(search)) ||
                    (t.Client != null && t.Client.Name.Contains(search)));
            }

            // Priority filter
            if (!string.IsNullOrWhiteSpace(priorityFilter) && Enum.TryParse<Priority>(priorityFilter, true, out _))
            {
                // Assuming t.Priority is stored as a string that matches enum names
                query = query.Where(t => t.Priority == priorityFilter);
            }

            // Status filter
            if (!string.IsNullOrWhiteSpace(statusFilter))
            {
                string dbStatusFilter = statusFilter;
                // Handle potential differences between URL filter value and DB storage for Arabic enums
                if (dbStatusFilter.Equals("غيرمكتملة", StringComparison.OrdinalIgnoreCase))
                    dbStatusFilter = Core.Enums.TaskStatus.غير_مكتملة.ToString();
                else if (dbStatusFilter.Equals("قيدالتنفيذ", StringComparison.OrdinalIgnoreCase))
                    dbStatusFilter = Core.Enums.TaskStatus.قيد_التنفيذ.ToString();
                else if (dbStatusFilter.Equals("مكتملة", StringComparison.OrdinalIgnoreCase))
                    dbStatusFilter = Core.Enums.TaskStatus.مكتملة.ToString();
                // Add more else if for other statuses if needed

                query = query.Where(t => t.TaskStatus == dbStatusFilter);
            }

            var totalCount = await query.CountAsync();

            var tasksData = await query
                .Include(t => t.Client)
                .Include(t => t.AssignedEmployee)
                .OrderByDescending(t => t.Deadline)
                .ThenByDescending(t => t.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(); // Fetch data first before complex conditional select

            // Now, project to TaskDto with the conditional logic
            var tasksDtoList = tasksData.Select(t =>
            {
                bool isTaskOwner = t.Responsible == employeeName || (t.AssignedEmployee != null && t.AssignedEmployee.Name == employeeName);
                bool isTaskCompleted = t.TaskStatus == Core.Enums.TaskStatus.مكتملة.ToString();
                return new TaskDto
                {
                    Id = t.Id,
                    ClientId = t.ClientId,
                    ClientName = t.Client != null ? t.Client.Name : "N/A",
                    ClientContactInfo = t.Client != null ? t.Client.Contact : "N/A",
                    TaskDescription = t.TaskDescription,
                    Priority = t.Priority,
                    Deadline = t.Deadline,
                    Responsible = t.Responsible,
                    AssignedEmployeeId = t.AssignedEmployeeId,
                    TaskStatus = t.TaskStatus,
                    DeadlineStatus = t.DeadlineStatus,
                    // Conditional TaskPrice: Admin sees all, Employee sees only their tasks' price
                    TaskPrice = isAdmin || isTaskOwner ? t.TaskPrice : (decimal?)null,
                    Comments = t.Comments,
                    // Conditional FileUrl: Admin sees all, Employee sees only their tasks' file
                    FileUrl = isAdmin || isTaskOwner ? t.FileUrl : null,
                    DoneAt = t.DoneAt,
                    // CanEdit Logic: Admin can always edit (unless completed), Employee can edit their own non-completed tasks
                    CanEdit = isAdmin ? !isTaskCompleted : (isTaskOwner && !isTaskCompleted),
                    RequiermentFileUrl = t.RequiermentFileUrl // Include RequiermentFileUrl if needed
                };
            }).ToList();


            return new TaskPagedResultDto
            {
                Tasks = tasksDtoList, // Use the projected list
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }
        public async Task<IEnumerable<TaskViewModel>> GetTasksForEmployeeViewModelAsync(string employeeName)
        {
            var tasks = await _unitOfWork.Tasks.GetQueryable(t => t.Responsible == employeeName)
                .Include(t => t.Client)
                .ToListAsync();

            return tasks.Select(t => new TaskViewModel
            {
                TaskId = t.Id.ToString(),
                ClientName = t.Client?.Name,
                ContactInfo = t.Client?.Contact,
                TaskDescription = t.TaskDescription,
                Priority = Enum.TryParse<Priority>(t.Priority, out var p) ? p : 0,
                Deadline = t.Deadline,
                Responsible = t.Responsible,
                TaskStatus = Enum.TryParse<Core.Enums.TaskStatus>(t.TaskStatus, out var ts) ? ts : 0,
                DeadlineStatus = Enum.TryParse<DeadlineStatus>(t.DeadlineStatus, out var ds) ? ds : 0,
                TaskPrice = t.TaskPrice,
                Comments = t.Comments,
                FileUrl = t.FileUrl // <-- Add this line

            });
        }

        public async System.Threading.Tasks.Task AddTaskAsync(TaskCreateViewModel model, string fileUrl)
        {
            var task = new Core.Models.Task
            {
                ClientId = model.ClientId,
                TaskDescription = model.TaskDescription,
                Priority = model.Priority.ToString(),
                Deadline =  model.Deadline,
                Responsible = model.Responsible,
                TaskStatus = model.TaskStatus.ToString(),
                DeadlineStatus = DeadlineStatus.في_الوقت_المحدد.ToString(),
                TaskPrice = model.TaskPrice,
                RequiermentFileUrl = fileUrl,
                Comments = model.Comments,
                AssignedEmployeeId=model.EmployeeId,
                
            };
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.CompleteAsync();

            // --- Send Email Notification ---
            // --- Send Email Notification ---
            if (task.AssignedEmployeeId.HasValue && task.AssignedEmployeeId.Value > 0)
            {
                EmployeeDTO assignedEmployee = await _employeeService.GetEmployee(task.AssignedEmployeeId.Value);

                if (assignedEmployee != null && !string.IsNullOrEmpty(assignedEmployee.Email))
                {
                    try
                    {
                        // --- DYNAMIC URL GENERATION ---
                        var httpContext = _httpContextAccessor.HttpContext;
                        string taskViewUrl = "N/A"; // Default if HttpContext is not available (e.g., background job)

                        if (httpContext != null)
                        {
                            // Create an ActionContext. We might not have RouteData directly in a service,
                            // so we create a basic one. For simple URL generation to an action, this usually works.
                            // If more complex routing is involved, passing IUrlHelper from controller is more robust.
                            var actionContext = new ActionContext(
                                httpContext,
                                new Microsoft.AspNetCore.Routing.RouteData(), // Basic RouteData
                                new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor() // Basic ActionDescriptor
                            );
                            var urlHelper = _urlHelperFactory.GetUrlHelper(actionContext);

                            taskViewUrl = urlHelper.Action(
                                action: "ViewTask",
                                controller: "Tasks",
                                values: new { id = task.Id }, // 'id' should match parameter name in ViewTask action
                                protocol: httpContext.Request.Scheme, // http or https
                                host: httpContext.Request.Host.ToString() // domain and port
                            );
                        }
                        else
                        {
                            Console.WriteLine("Warning: HttpContext is not available in TaskService. Cannot generate absolute URL for email.");
                            // Fallback or decide how to handle this. Maybe a configured base URL.
                            // For now, we'll use a relative path if absolute fails.
                            // This would require the user's email client to resolve it based on where they are, which might not work.
                            taskViewUrl = $"/Tasks/ViewTask/{task.Id}"; // Relative path as a last resort
                        }
                        // --- END OF DYNAMIC URL GENERATION ---


                        var templatePath = Path.Combine(_webHostEnvironment.WebRootPath, "templates", "email", "NewTaskNotification.html");
                        // Or if not in wwwroot: Path.Combine(_webHostEnvironment.ContentRootPath, "EmailTemplates", "NewTaskNotification.html");

                        if (!File.Exists(templatePath))
                        {
                            Console.WriteLine($"Email template not found at: {templatePath}");
                            // Decide how to handle: throw error, send plain text, or skip email.
                            // For now, we'll log and potentially skip.
                        }
                        else
                        {
                            string emailBody = await File.ReadAllTextAsync(templatePath);

                            emailBody = emailBody.Replace("{{EmployeeName}}", assignedEmployee.Name)
                                                 .Replace("{{TaskDescription}}", task.TaskDescription.Length > 100 ? task.TaskDescription.Substring(0, 100) + "..." : task.TaskDescription)
                                                 .Replace("{{TaskDeadline}}", task.Deadline.ToString("dddd, dd MMMM yyyy", new System.Globalization.CultureInfo("ar-EG")))
                                                 .Replace("{{TaskPriority}}", System.Text.RegularExpressions.Regex.Replace(task.Priority.ToString(), "_", " "))
                                                 .Replace("{{TaskUrl}}", taskViewUrl)
                                                 .Replace("{{CurrentYear}}", DateTime.Now.Year.ToString());

                            await _mailingService.SendEmailAsync(
                                assignedEmployee.Email,
                                $"مهمة جديدة أسندت إليك: {task.TaskDescription.Substring(0, Math.Min(task.TaskDescription.Length, 40))}...",
                                emailBody,
                                null
                            );
                            Console.WriteLine($"Task notification email sent to {assignedEmployee.Email} for task {task.Id}. URL: {taskViewUrl}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to send task notification email for task {task.Id}: {ex.ToString()}");
                    }
                }
                else
                {
                    Console.WriteLine($"Could not send task notification: Employee ID {task.AssignedEmployeeId} not found or has no email.");
                }
            }
        }

        public async Task<TaskEditViewModel> GetTaskEditViewModelAsync(int id, bool isAdmin, string employeeName)
        {
            var task = await _unitOfWork.Tasks.GetQueryable(t => t.Id == id)
                .Include(t => t.Client)
                .FirstOrDefaultAsync();

            if (task == null)
                return null;

            // Only allow employee to edit if they are responsible
            if (!isAdmin && task.Responsible != employeeName)
                return null;

            return new TaskEditViewModel
            {
                TaskId = task.Id.ToString(),
                ClientId = task.ClientId?.ToString(),
                ClientName = task.Client?.Name,
                ContactInfo = task.Client?.Contact,
                TaskDescription = task.TaskDescription,
                Priority = Enum.TryParse<Priority>(task.Priority, out var p) ? p : 0,
                Deadline = task.Deadline,
                Responsible = task.Responsible,
                TaskStatus = Enum.TryParse<Core.Enums.TaskStatus>(task.TaskStatus, out var ts) ? ts : 0,
                DeadlineStatus = Enum.TryParse<DeadlineStatus>(task.DeadlineStatus, out var ds) ? ds : 0,
                TaskPrice = task.TaskPrice,
                Comments = task.Comments,
                ResponsibleId=task.AssignedEmployeeId?.ToString(),
                IsAdmin = isAdmin
            };
        }

        public async Task<bool> EditTaskAsync(TaskEditViewModel model, bool isAdmin, string employeeName, string? fileUrl, string RequiermentUrl)
        {
            if (!int.TryParse(model.TaskId, out var id))
                return false;

            var task = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (task == null)
                return false;

            // Only allow employee to edit if they are responsible
            if (!isAdmin && task.Responsible != employeeName)
                return false;

            if (isAdmin)
            {
                task.TaskDescription = model.TaskDescription;
                task.Priority = model.Priority.ToString();
                task.TaskPrice = model.TaskPrice;
                // Admin can change status and other fields
            }

            // Both admin and employee can update status and upload file
            task.TaskStatus = model.TaskStatus.ToString();
            if (!string.IsNullOrEmpty(fileUrl))
                task.FileUrl = fileUrl;
            if (!string.IsNullOrEmpty(RequiermentUrl))
                task.RequiermentFileUrl = RequiermentUrl;
            task.Comments = model.Comments;

            // DeadlineStatus logic: if completed before deadline, في_الوقت_المحدد, else متأخر
            if (task.TaskStatus == Core.Enums.TaskStatus.مكتملة.ToString())
            {
               
                    if (DateTime.Now.Date <= task.Deadline.Date)
                        task.DeadlineStatus = DeadlineStatus.في_الوقت_المحدد.ToString();
                    else
                        task.DeadlineStatus = DeadlineStatus.متأخر.ToString();
                    task.DoneAt = DateTime.Now; // Set DoneAt when task is completed
                
            }

            _unitOfWork.Tasks.Update(task);
            await _unitOfWork.CompleteAsync();
            return true;
        }
        public async Task<bool> DeleteTaskAsync(int taskId) // deletedByUserName for auditing (optional)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task == null)
            {
                return false; // Task not found
            }


           await _unitOfWork.Tasks.DeleteAsync(task); // Mark as updated for soft delete
            await _unitOfWork.CompleteAsync();
            return true;

         
        }

        public async Task<TaskViewModel> GetTaskViewModelAsync(int id)
        {
            var task = await _unitOfWork.Tasks.GetQueryable(t => t.Id == id)
                .Include(t => t.Client)
                .FirstOrDefaultAsync();

            if (task == null)
                return null;

            return new TaskViewModel
            {
                TaskId = task.Id.ToString(),
                ClientName = task.Client?.Name,
                ContactInfo = task.Client?.Contact,
                TaskDescription = task.TaskDescription,
                Priority = Enum.TryParse<Priority>(task.Priority, out var p) ? p : 0,
                Deadline = task.Deadline,
                Responsible = task.Responsible,
                TaskStatus = Enum.TryParse<Core.Enums.TaskStatus>(task.TaskStatus, out var ts) ? ts : 0,
                DeadlineStatus = Enum.TryParse<DeadlineStatus>(task.DeadlineStatus, out var ds) ? ds : 0,
                TaskPrice = task.TaskPrice,
                Comments = task.Comments,
                FileUrl = task.FileUrl // <-- Add this line

            };
        }
    }
}
