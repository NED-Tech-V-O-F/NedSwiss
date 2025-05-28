using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace NedSwiss.Core.Interfaces
{
    public interface ITaskFileService
    {
        /// <summary>
        /// Returns a FileResult for the file associated with the given taskId, or null if not found or not allowed.
        /// </summary>
        Task<FileResult> GetTaskFileAsync(int taskId);
    }
}
