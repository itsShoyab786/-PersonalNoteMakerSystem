using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MimeKit;
using Notes.Core.Configuration;
using Notes.Core.Interfaces.Services;

namespace Notes.Infrastructure.Email
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly IConfiguration _configuration;

        public EmailService(IOptions<EmailSettings> options, IConfiguration configuration)
        {
            _settings = options.Value;
            _configuration = configuration;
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
            await client.AuthenticateAsync(_settings.Username, _settings.Password);
            await client.SendAsync(message);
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

        public async Task SendPasswordResetEmailAsync(string email, string resetLink)
        {
            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:FromEmail"]));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = "Reset Your Password";
            message.Body = new TextPart("html")
            {
                Text = $"""
                    <html>
                    <body>

                    <h2>Password Reset</h2>
                    <p>
                        We received a request to reset your password.
                    </p>
                    <p>
                        Click the button below to reset your password.
                    </p>
                    <p>
                        <a href="{resetLink}"
                           style="
                           background-color:#007bff;
                           color:white;
                           padding:12px 20px;
                           text-decoration:none;
                           border-radius:5px;">
                           Reset Password
                        </a>
                    </p>
                    <p>
                        This link will expire in 15 minutes.
                    </p>
                    <p>
                        If you did not request a password reset,
                        you can safely ignore this email.
                    </p>
                    </body>
                    </html>
                    """
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_configuration["EmailSettings:SmtpServer"], int.Parse(_configuration["EmailSettings:Port"]!), SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_configuration["EmailSettings:Username"], _configuration["EmailSettings:Password"]);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
    }
}

