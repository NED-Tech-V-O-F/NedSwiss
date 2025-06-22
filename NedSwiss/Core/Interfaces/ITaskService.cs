using System.Collections.Generic;
using System.Threading.Tasks;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Models.ViewModels.Task;

namespace NedSwiss.Core.Interfaces
{
    public interface ITaskService
    {
        Task<NedSwiss.Core.Models.Task> GetTask(int Id);
        Task<TaskViewModel> GetTaskDetailsViewModelAsync(int taskId, bool isAdmin, string currentEmployeeName);

        Task<TaskPagedResultDto> GetTasksPagedAsync(
                  string search,
                  string priority,
                  string status,
                  bool isAdmin,
                  string employeeName,
                  int pageIndex,
                  int pageSize);
        Task<IEnumerable<TaskViewModel>> GetTasksForEmployeeViewModelAsync(string employeeName);
        Task AddTaskAsync(TaskCreateViewModel model, string fileUrl);
        Task<TaskEditViewModel> GetTaskEditViewModelAsync(int id, bool isAdmin, string employeeName);
        Task<bool> EditTaskAsync(TaskEditViewModel model, bool isAdmin, string employeeName, string? fileUrl, string RequiermentUrl);
        Task<TaskViewModel> GetTaskViewModelAsync(int id);
        Task<bool> DeleteTaskAsync(int taskId); // deletedByUserName for auditing (optional)

    }

}
