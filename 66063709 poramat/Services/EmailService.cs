using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace _66063709_poramat.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpHost = _config["Smtp:Host"];
            var smtpPort = int.Parse(_config["Smtp:Port"] ?? "587");
            var smtpLogin = _config["Smtp:Login"];
            var smtpPassword = _config["Smtp:Password"];
            var fromEmail = _config["Smtp:FromEmail"];
            var fromName = _config["Smtp:FromName"];

            if (string.IsNullOrEmpty(fromEmail))
            {
                throw new Exception("Smtp:FromEmail is not configured in appsettings.json");
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, fromEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = body };
            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                try
                {
                    // For Brevo on Port 587, we use StartTls
                    await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);

                    // Authenticate
                    await client.AuthenticateAsync(smtpLogin, smtpPassword);

                    // Send message
                    await client.SendAsync(message);

                    await client.DisconnectAsync(true);
                    
                    Console.WriteLine($"MailKit: Email sent successfully to {toEmail}");
                }
                catch (Exception ex)
                {
                    throw new Exception($"MailKit SMTP Error: {ex.Message}", ex);
                }
            }
        }
    }
}
