using Notes.Core.Dtos;

namespace Notes.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<UserResponseDto> Register(RegisterRequest model);
        Task<string> LoginAsync(LoginRequest request);
        Task<LoginResponse> VerifyOtpAsync(VerifyOtpRequest request);
    }
}
