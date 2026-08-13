using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Notes.Core.Configuration;
using Notes.Core.Interfaces.Services;

namespace Notes.Infrastructure.Email
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string body)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;
            message.Body = new TextPart("plain")
            {
                Text = body
            };

            using var client = new SmtpClient();
            await client.ConnectAsync(_settings.SmtpServer, _settings.Port, SecureSocketOptions.StartTls);
            //await client.AuthenticateAsync(_settings.Username, _settings.Password);
            //await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public async Task SendOtpAsync(string email, string otp)
        {
            var subject = "Your Notes App OTP";

            var body =
                $"Your OTP is: {otp}\n\n" +
                "This OTP is valid for 5 minutes.\n\n" +
                "If you did not request this OTP, " +
                "please ignore this email.";

            await SendEmailAsync(email, subject, body);
        }
    }
}
