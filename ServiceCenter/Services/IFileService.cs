using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public interface IFileService
    {
        Task<string> UploadFileAsync(IFormFile file, string folder);
        Task<bool> DeleteFileAsync(string filePath);
        bool IsValidFile(IFormFile file);
        string GetFileUrl(string fileName);
    }
}