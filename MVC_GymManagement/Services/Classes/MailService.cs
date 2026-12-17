

using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MVC_GymManagement.MailHelper;
using MVC_GymManagement.Services.Interfaces;
using IMailService = MVC_GymManagement.Services.Interfaces.IMailService;

namespace MVC_GymManagement.Services.Classes
{
    public class MailService : IMailService
    {
        private readonly MailSettings _mailSettings;
        public MailService(IOptions<MailSettings> options) => _mailSettings = options.Value;
       
        public async Task SendEmailAsync(Email email, CancellationToken ct = default)
        {
            var mail = new MimeMessage
            {
               Subject = email.Subject
            };
            mail.From.Add(new MailboxAddress (_mailSettings.DisplayName , _mailSettings.Email));

            mail.To.Add(MailboxAddress.Parse(email.To));

            mail.Body = new TextPart("html")
            {
                Text = email.Body
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(_mailSettings.Host , _mailSettings.Port , MailKit.Security.SecureSocketOptions.StartTls , ct);

            await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password, ct);

            await smtp.SendAsync(mail,ct);

            await smtp.DisconnectAsync(true, ct);
        }
    }
}
