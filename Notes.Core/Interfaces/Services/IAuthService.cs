using Notes.Core.Dtos;

namespace Notes.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<UserResponseDto> Register(RegisterRequest model);
        Task<string> LoginAsync(LoginRequest request);
        Task<string> VerifyOtpAsync(VerifyOtpRequest request);
    }
}
