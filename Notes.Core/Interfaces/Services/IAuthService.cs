using Notes.Core.Common;
using Notes.Core.Dtos.RequestDtos;
using Notes.Core.Dtos.ResponseDtos;

namespace Notes.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ApiResponse<UserResponseDto>> Register(RegisterRequest model);
        Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);
        Task<ApiResponse<LoginResponse>> VerifyOtpAsync(VerifyOtpRequest request);
        Task<string> ForgotPassword(ForgotPasswordRequestDto model);
        Task<string> ResetPassword(ResetPasswordRequestDto model);
        Task<ApiResponse<LoginResponse>> ResendOtp(ResendOtpRequest request);
    }
}
