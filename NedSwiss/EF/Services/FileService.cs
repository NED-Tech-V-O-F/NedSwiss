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

            // Ensure the folder path is relative and does not start with a slash for combining later
            var relativeFolderPath = folder.TrimStart('/', '\\');
            var uploadsRoot = Path.Combine(_env.WebRootPath, relativeFolderPath);

            if (!Directory.Exists(uploadsRoot))
            {
                Directory.CreateDirectory(uploadsRoot);
            }

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var fullFilePath = Path.Combine(uploadsRoot, fileName);

            using (var stream = new FileStream(fullFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return the web-accessible relative path (starts with /)
            return $"/{relativeFolderPath}/{fileName}".Replace('\\', '/'); // Ensure forward slashes for web
        }

        public void DeleteFile(string relativeFilePath) // Parameter name changed for clarity
        {
            try
            {
                if (string.IsNullOrEmpty(relativeFilePath))
                    return;

                var fullPath = GetFileFullPath(relativeFilePath); // Use the helper method

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
                else
                {
                    // Optionally log that the file was not found for deletion
                    Console.WriteLine($"File not found for deletion: {fullPath}");
                }
            }
            catch (IOException ioEx) // More specific exception for file operations
            {
                // Log the exception ioEx.ToString()
                // Consider if this should throw or just log and continue
                Console.WriteLine($"IO Error deleting file {relativeFilePath}: {ioEx.Message}");
                // throw; // Rethrow if you want the caller to handle it explicitly
            }
            catch (Exception ex) // General catch for other unexpected issues
            {
                // Log the exception ex.ToString()
                Console.WriteLine($"Generic Error deleting file {relativeFilePath}: {ex.Message}");
                // Consider rethrowing or specific error handling
                // throw new Exception("An error occurred while deleting the application file.", ex);
            }
        }

        // This helper method correctly constructs the full physical path
        public string GetFileFullPath(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
            {
                throw new ArgumentNullException(nameof(relativePath), "Relative path cannot be null or empty.");
            }

            // Trim leading slashes (both forward and backward) from the relativePath
            // so Path.Combine works correctly.
            string pathSegment = relativePath.TrimStart('/', '\\');

            // Combine with WebRootPath
            string fullPath = Path.Combine(_env.WebRootPath, pathSegment);

            // Normalize the path to ensure correct directory separators for the OS
            return Path.GetFullPath(fullPath);
        }

        // (If you add GetFileAsync as discussed for downloads)
        public async Task<(byte[] fileBytes, string contentType, string fileName)> GetFileAsync(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
            {
                throw new ArgumentNullException(nameof(relativePath));
            }

            var fullPath = GetFileFullPath(relativePath);

            if (!File.Exists(fullPath))
            {
                // Consider throwing FileNotFoundException or returning null tuple
                return (null, null, null);
            }

            var fileBytes = await File.ReadAllBytesAsync(fullPath);
            var contentType = "application/octet-stream"; // Generic, or determine from file extension
            var fileName = Path.GetFileName(fullPath);

            return (fileBytes, contentType, fileName);
        }
    }
}