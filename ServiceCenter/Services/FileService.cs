using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using ServiceCenter.Configurations;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly StorageSettings _storageSettings;

        public FileService(IWebHostEnvironment environment, IOptions<StorageSettings> storageSettings)
        {
            _environment = environment;
            _storageSettings = storageSettings.Value;
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folder)
        {
            if (!IsValidFile(file))
                throw new ArgumentException("Файл не прошел проверку");

            var uploadPath = Path.Combine(_environment.WebRootPath, _storageSettings.UploadPath, folder);
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine(_storageSettings.UploadPath, folder, fileName).Replace("\\", "/");
        }

        public async Task<bool> DeleteFileAsync(string filePath)
        {
            var fullPath = Path.Combine(_environment.WebRootPath, filePath);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return await Task.FromResult(true);
            }
            return false;
        }

        public bool IsValidFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            if (file.Length > _storageSettings.MaxFileSizeMB * 1024 * 1024)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return _storageSettings.AllowedExtensions.Contains(extension);
        }

        public string GetFileUrl(string fileName)
        {
            return $"/{fileName}";
        }
    }
}