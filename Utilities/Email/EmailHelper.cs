using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Threading.Tasks;

namespace Utilities
{
    public class EmailHelper : IEmailHelper
    {
        private readonly EmailSettings _emailSettings;

        public EmailHelper(EmailSettings emailSettings)
        {
            _emailSettings = emailSettings;
        }

        public async Task<bool> IsValidEmail(string email)
        {
            if (InternetAddress.TryParse(email, out var address))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task SendEmail(string toEmail, string type, string subject, string messageBody)
        {
            string fromEmail = _emailSettings.Email;
            string keyApplication = _emailSettings.KeyApplication;

            string smtpServer = _emailSettings.Host;
            int smtpPort = _emailSettings.Port;

            MimeMessage message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.EmailName, fromEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;
            message.Body = new TextPart(type)
            {
                Text = messageBody
            };

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync(smtpServer, smtpPort, false);
                await client.AuthenticateAsync(fromEmail, keyApplication);
                await client.SendAsync(message);

                await client.DisconnectAsync(true);
            }
        }
    }

}
