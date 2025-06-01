using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

        public TaskService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TaskPagedResultDto> GetTasksPagedAsync(
                 string search,
                 string priorityFilter, // Renamed for clarity
                 string statusFilter,   // Renamed for clarity
                 bool isAdmin,
                 string employeeName,   
                 int pageIndex,
                 int pageSize)
        {
            var query = _unitOfWork.Tasks.GetQueryable(null);
              

            // Role-based filtering
            if (!isAdmin)
            {
                query = query.Where(t => t.Responsible == employeeName || (t.AssignedEmployee != null && t.AssignedEmployee.Name == employeeName));
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(t => t.TaskDescription.Contains(search)||(t.Responsible!=null &&t.Responsible.Contains(search)) || (t.Client != null && t.Client.Name.Contains(search)));
            }

            // Priority filter (assuming Priority enum values like "High", "Medium", "Low" are stored as strings)
            if (!string.IsNullOrWhiteSpace(priorityFilter) && Enum.TryParse<Priority>(priorityFilter, true, out _)) // Validate it's a valid enum name
            {
                query = query.Where(t => t.Priority == priorityFilter);
            }

            // Status filter (assuming TaskStatus enum values like "Completed", "InProgress", "Uncompleted" are stored as strings)
            // The view sends "InProgress" for "In Progress", so we match that.
            if (!string.IsNullOrWhiteSpace(statusFilter))
            {
                // Normalize the filter value if needed, or ensure the DB stores values like "InProgress"
                string dbStatusFilter = statusFilter; // Assuming statusFilter from view already matches DB storage like "InProgress"
                if (dbStatusFilter == "غيرمكتملة")
                    dbStatusFilter = Core.Enums.TaskStatus.غير_مكتملة.ToString();
                else if (dbStatusFilter == "قيدالتنفيذ")
                    dbStatusFilter = Core.Enums.TaskStatus.قيد_التنفيذ.ToString();
              
                  
                    query = query.Where(t => t.TaskStatus == dbStatusFilter);
                
            }
            query .Include(t => t.Client)
                .Include(t => t.AssignedEmployee); // If you want to pull employee details from relation

            var totalCount = await query.CountAsync();

            var tasks = await query
                .OrderByDescending(t => t.Deadline) // Or t.Id or other preferred default sort
                .ThenByDescending(t => t.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    ClientId = t.ClientId,
                    ClientName = t.Client != null ? t.Client.Name : "N/A",
                    ClientContactInfo = t.Client != null ? t.Client.Contact : "N/A",
                    TaskDescription = t.TaskDescription,
                    Priority = t.Priority, // Stored as string
                    Deadline = t.Deadline,
                    Responsible = t.Responsible, // Employee Name directly assigned
                    AssignedEmployeeId = t.AssignedEmployeeId,
                    TaskStatus = t.TaskStatus, // Stored as string
                    DeadlineStatus = t.DeadlineStatus, // Stored as string
                    TaskPrice = t.TaskPrice,
                    Comments = t.Comments,
                    FileUrl = t.FileUrl,
                    DoneAt = t.DoneAt
                })
                .OrderByDescending(t => t.Id) // Ensure consistent ordering
                .ToListAsync();

            return new TaskPagedResultDto
            {
                Tasks = tasks,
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
                FileUrl = fileUrl,
                Comments = model.Comments,
                AssignedEmployeeId=model.EmployeeId,
                
            };
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.CompleteAsync();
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
                IsAdmin = isAdmin
            };
        }

        public async Task<bool> EditTaskAsync(TaskEditViewModel model, bool isAdmin, string employeeName, string fileUrl)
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
