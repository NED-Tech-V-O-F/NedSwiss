using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace NedSwiss.EF.Services
{
    public class TaskFileService : ITaskFileService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public TaskFileService(IUnitOfWork unitOfWork, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _env = env;
        }

        public async Task<FileResult> GetTaskFileAsync(int taskId)
        {
            var task = await _unitOfWork.Tasks.GetQueryable(t => t.Id == taskId).FirstOrDefaultAsync();
            if (task == null || string.IsNullOrEmpty(task.FileUrl) || task.TaskStatus != Core.Enums.TaskStatus.مكتملة.ToString())
                return null;

            var filePath = Path.Combine(_env.WebRootPath, task.FileUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(filePath))
                return null;

            var fileName = Path.GetFileName(filePath);
            var contentType = "application/octet-stream";
            return new PhysicalFileResult(filePath, contentType)
            {
                FileDownloadName = fileName
            };
        }
    }
}
