using Notes.Core.Dtos.RequestDtos;
using Notes.Core.Dtos.ResponseDtos;

namespace Notes.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<UserResponseDto> Register(RegisterRequest model);
        Task<string> LoginAsync(LoginRequest request);
        Task<string> VerifyOtpAsync(VerifyOtpRequest request);
        Task<string> ForgotPassword(ForgotPasswordRequestDto model);
        Task<string> RestPassword(ResetPasswordRequestDto model);
    }
}
