using MailKit.Net.Smtp;
using MimeKit;
using Notes.Core.Interfaces.Services;

namespace Notes.Infrastructure.Email
{
    public class EmailService : IEmailService
    {
        public async Task SendEmailAsync(string email, string subject, string body)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("Notes App", "your-email@gmail.com"));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;
            message.Body =
            new TextPart("plain")
            {
                Text = body
            };

            using var client = new SmtpClient();

            await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
            await client.AuthenticateAsync("your-email@gmail.com", "your-app-password");
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
