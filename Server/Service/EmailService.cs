using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using RoleBasedAuth.Server.Models;

namespace RoleBasedAuth.Server.Service
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<string> SendEmail(RequestDto request)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(_config["EmailUsername"]));
                email.To.Add(MailboxAddress.Parse(request.To));
                email.Subject = request.Subject;
                email.Body = new TextPart(TextFormat.Html) { Text = request.Message };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_config["EmailHost"], 587, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_config["EmailUsername"], _config["EmailPassword"]);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                return "Mail Sent";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}