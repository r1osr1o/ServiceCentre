using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using ServiceCenter.Configurations;

namespace ServiceCenter.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            using var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
            {
                EnableSsl = _emailSettings.EnableSsl,
                UseDefaultCredentials = _emailSettings.UseDefaultCredentials
            };

            if (!string.IsNullOrEmpty(_emailSettings.Username))
            {
                client.Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password);
            }

            var message = new MailMessage
            {
                From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            message.To.Add(to);

            await client.SendMailAsync(message);
        }

        public async Task SendOrderStatusEmailAsync(string to, string orderNumber, string status)
        {
            var subject = $"Статус заказа #{orderNumber} изменен";
            var body = $@"
                <h2>Уважаемый клиент!</h2>
                <p>Статус вашего заказа #{orderNumber} изменен на: <strong>{status}</strong></p>
                <p>Вы можете отслеживать статус заказа в личном кабинете.</p>
                <br/>
                <p>С уважением,<br/>ServiceCenter Pro</p>";

            await SendEmailAsync(to, subject, body);
        }

        public async Task SendWelcomeEmailAsync(string to, string name)
        {
            var subject = "Добро пожаловать в ServiceCenter Pro!";
            var body = $@"
                <h2>Здравствуйте, {name}!</h2>
                <p>Вы успешно зарегистрировались в системе ServiceCenter Pro.</p>
                <p>Теперь вы можете:</p>
                <ul>
                    <li>Отслеживать статус ваших заказов</li>
                    <li>Просматривать историю ремонтов</li>
                    <li>Оформлять новые заявки онлайн</li>
                </ul>
                <br/>
                <p>С уважением,<br/>ServiceCenter Pro</p>";

            await SendEmailAsync(to, subject, body);
        }
    }
}