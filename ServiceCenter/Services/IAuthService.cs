using ServiceCenter.ViewModels;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(LoginViewModel model);
        Task<AuthResult> RegisterAsync(RegisterViewModel model);
        Task LogoutAsync();
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string RedirectUrl { get; set; }
        public string UserType { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
    }
}