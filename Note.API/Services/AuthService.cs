using AutoMapper;
using Notes.Core.Common;
using Notes.Core.Dtos.RequestDtos;
using Notes.Core.Dtos.ResponseDtos;
using Notes.Core.Entities;
using Notes.Core.Interfaces.Repository;
using Notes.Core.Interfaces.Services;
using System.Security.Cryptography;

namespace Note.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public AuthService(IUnitOfWork unitOfWork, IMapper mapper, IJwtService jwtService, IEmailService emailService, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _jwtService = jwtService;
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<ApiResponse<UserResponseDto>> Register(RegisterRequest model)
        {
            var apiResponse = new ApiResponse<UserResponseDto>();
            var existingUser = (await _unitOfWork.Users.GetAllAsync()).FirstOrDefault(x => x.Email == model.Email);

            if (existingUser != null)
            {
                apiResponse.Success = false;
                apiResponse.Message = "Email already exist.";
                return apiResponse;
            }

            var user = _mapper.Map<User>(model);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveAsync();
            apiResponse.Data = _mapper.Map<UserResponseDto>(user);

            apiResponse.Success = true;
            apiResponse.Message = "Registration successful.";
            return apiResponse;
        }

        public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest model)
        {
            var apiResponse = new ApiResponse<LoginResponse>();
            var user = (await _unitOfWork.Users.FindAsync(x => x.Email == model.Email)).FirstOrDefault();

            if (user == null)
            {
                apiResponse.Success = false;
                apiResponse.Message = "Invalid email or password.";
                return apiResponse;
            }

            // Check account lock
            if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
            {
                var remaining = user.LockoutEnd.Value - DateTime.UtcNow;
                apiResponse.Success = false;
                apiResponse.Message = $"Account is locked. Try again after {Math.Ceiling(remaining.TotalMinutes)} minutes.";
                return apiResponse;
            }

            // If previous lock expired
            if (user.LockoutEnd.HasValue && user.LockoutEnd.Value <= DateTime.UtcNow)
            {
                user.LockoutEnd = null;
                user.FailedLoginAttempts = 0;
            }

            // Verify password
            var passwordValid = BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash);

            if (!passwordValid)
            {
                user.FailedLoginAttempts++;
                if (user.FailedLoginAttempts >= 3)
                {
                    user.LockoutEnd = DateTime.UtcNow.AddMinutes(10);
                    user.FailedLoginAttempts = 0;
                    _unitOfWork.Users.Update(user);
                    await _unitOfWork.SaveAsync();

                    apiResponse.Success = false;
                    apiResponse.Message = "Account locked for 10 minutes because of 3 failed login attempts.";
                    return apiResponse;
                }

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveAsync();
                var attemptsLeft = 3 - user.FailedLoginAttempts;

                apiResponse.Success = false;
                apiResponse.Message = $"Invalid email or password. {attemptsLeft} attempt(s) remaining.";
                return apiResponse;
            }

            // Successful login
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;

            // Generate OTP
            var otp = GenerateOtp();
            user.LoginOtp = otp;
            user.OtpExpiry = DateTime.UtcNow.AddMinutes(5);

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();

            await _emailService.SendOtpAsync(user.Email, otp);
            // Generate JWT here
            var token = _jwtService.GenerateToken(user.Id, user.Email);
            apiResponse.Success = true;
            apiResponse.Data = new LoginResponse { Token = token };
            return apiResponse;
        }

        public async Task<ApiResponse<LoginResponse>> VerifyOtpAsync(VerifyOtpRequest model)
        {
            var user = (await _unitOfWork.Users.FindAsync(x => x.Email == model.Email)).FirstOrDefault();
            if (user == null)
            {
                return ApiResponse<LoginResponse>.ErrorResponse("Invalid OTP.");
            }

            // Check OTP exists
            if (string.IsNullOrEmpty(user.LoginOtp))
            {
                return ApiResponse<LoginResponse>.ErrorResponse("OTP not found. Please request a new OTP.");
            }

            // Check OTP expiry
            if (!user.OtpExpiry.HasValue || user.OtpExpiry.Value <= DateTime.UtcNow)
            {
                user.LoginOtp = null;
                user.OtpExpiry = null;
                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveAsync();
                return ApiResponse<LoginResponse>.ErrorResponse("OTP has expired. Please request a new OTP.");
            }

            // Check OTP
            if (user.LoginOtp != model.OTP)
            {
                user.FailedLoginAttempts++;
                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveAsync();
                return ApiResponse<LoginResponse>.ErrorResponse("Invalid OTP.");
            }

            // OTP is valid
            user.LoginOtp = null;
            user.OtpExpiry = null;
            user.FailedLoginAttempts = 0;
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();

            // Generate final JWT
            var token = _jwtService.GenerateToken(user.Id, user.Email);
            return ApiResponse<LoginResponse>.SuccessResponse(
                new LoginResponse
                {
                    Token = token,
                    Expiry = DateTime.UtcNow.AddMinutes(30)
                },
                "OTP verified successfully.",
                true);
        }

        public async Task<string> ForgotPassword(ForgotPasswordRequestDto model)
        {
            var user = (await _unitOfWork.Users.FindAsync(x => x.Email == model.Email)).FirstOrDefault();

            if (user == null)
            {
                return "If an account exists with this email address, " + "you will receive a password reset link shortly.";
            }

            var tokenBytes = RandomNumberGenerator.GetBytes(32);
            var token = Convert.ToBase64String(tokenBytes).Replace("+", "-").Replace("/", "_").Replace("=", "");
            user.PasswordResetToken = token;
            user.PasswordResetTokenExpiry = DateTime.UtcNow.AddMinutes(15);
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();

            var webBaseUrl = _configuration["ApplicationUrls:WebBaseUrl"];
            var resetLink = $"{webBaseUrl}/Account/ResetPassword" + $"?email={Uri.EscapeDataString(user.Email)}" + $"&token={Uri.EscapeDataString(token)}";

            // Send reset email
            await _emailService.SendPasswordResetEmailAsync(user.Email, resetLink);
            return "If an account exists with this email address, " + "you will receive a password reset link shortly.";
        }
        public async Task<string> ResetPassword(ResetPasswordRequestDto request)
        {
            var user = (await _unitOfWork.Users.FindAsync(x => x.Email == request.Email)).FirstOrDefault();

            if (user == null)
            {
                return "Invalid reset request.";
            }

            if (string.IsNullOrEmpty(user.PasswordResetToken))
            {
                return "Invalid reset token.";
            }

            if (user.PasswordResetToken != request.Token)
            {
                return "Invalid reset token.";
            }

            if (user.PasswordResetTokenExpiry == null || user.PasswordResetTokenExpiry < DateTime.UtcNow)
            {
                return "Reset token has expired.";
            }

            if (request.NewPassword != request.ConfirmPassword)
            {
                return "Passwords do not match.";
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

            // Invalidate token after successful reset
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;

            // Reset login lock
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();
            return "Password has been reset successfully.";
        }


        public async Task<ApiResponse<LoginResponse>> ResendOtp(ResendOtpRequest request)
        {
            var apiResponse = new ApiResponse<LoginResponse>();
            var user = (await _unitOfWork.Users.FindAsync(x => x.Email == request.Email)).FirstOrDefault();

            if (user == null)
            {
                apiResponse.Success = false;
                apiResponse.Message = "Invalid email or password.";
                return apiResponse;
            }

            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;

            // Generate OTP
            var otp = GenerateOtp();
            user.LoginOtp = otp;
            user.OtpExpiry = DateTime.UtcNow.AddMinutes(5);

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();

            await _emailService.SendOtpAsync(user.Email, otp);
            // Generate JWT here
            var token = _jwtService.GenerateToken(user.Id, user.Email);
            apiResponse.Success = true;
            apiResponse.Data = new LoginResponse { Token = token };
            return apiResponse;

        }

        #region private methods
        private string GenerateOtp()
        {
            return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        }

        #endregion
    }
}
