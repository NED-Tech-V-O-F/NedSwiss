using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace NedSwiss.Core.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveFileAsync(IFormFile file, string folder = "uploads");
        void DeleteFile(string filePath);

    }
}
