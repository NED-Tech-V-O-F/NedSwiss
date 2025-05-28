using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using NedSwiss.Core.Interfaces;
using System;
using System.IO;
using System.Threading.Tasks;

namespace NedSwiss.EF.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string folder = "uploads")
        {
            if (file == null || file.Length == 0) return null;
            var uploads = Path.Combine(_env.WebRootPath, folder);
            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploads, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return $"/{folder}/{fileName}";
        }
    }
}
