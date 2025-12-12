using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace Book_Shop_API.Utilities
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public EmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Simple logic using SMTP details from appsettings if available, or just logging for now.
            // Assuming we might have "EmailSettings" section.
            var emailSettings = _configuration.GetSection("EmailSettings");
            var host = emailSettings["Host"];
            var port = emailSettings["Port"];
            var fromEmail = emailSettings["FromEmail"];

            if (!string.IsNullOrEmpty(host) && !string.IsNullOrEmpty(port) && !string.IsNullOrEmpty(fromEmail))
            {
                using (var client = new SmtpClient(host, int.Parse(port)))
                {
                    client.Credentials = new NetworkCredential(fromEmail, emailSettings["Password"]);
                    client.EnableSsl = true;
                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(fromEmail),
                        Subject = subject,
                        Body = htmlMessage,
                        IsBodyHtml = true
                    };
                    mailMessage.To.Add(email);
                    await client.SendMailAsync(mailMessage);
                }
            }
            else
            {
                // Log for development if no host configured
                Console.WriteLine($"[EmailSender] To: {email}, Subject: {subject}");
            }
        }
    }
}
