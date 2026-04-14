using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendOrderStatusEmailAsync(string to, string orderNumber, string status);
        Task SendWelcomeEmailAsync(string to, string name);
    }
}