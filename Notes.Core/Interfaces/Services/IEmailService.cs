namespace Notes.Core.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string email, string subject, string body);
        Task SendOtpAsync(string email, string otp);
    }
}
