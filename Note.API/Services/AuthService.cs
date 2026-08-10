using AutoMapper;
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

        public AuthService(IUnitOfWork unitOfWork, IMapper mapper, IJwtService jwtService, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _jwtService = jwtService;
            _emailService = emailService;
        }

        public async Task<UserResponseDto> Register(RegisterRequest model)
        {
            var existingUser = (await _unitOfWork.Users.GetAllAsync()).FirstOrDefault(x => x.Email == model.Email);

            if (existingUser != null)
            {
                throw new Exception("Email already exists");
            }

            var user = _mapper.Map<User>(model);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveAsync();
            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<string> LoginAsync(LoginRequest model)
        {
            var user = (await _unitOfWork.Users.FindAsync(x => x.Email == model.Email)).FirstOrDefault();

            if (user == null)
            {
                return "Invalid email or password.";
            }

            // Check account lock
            if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
            {
                var remaining = user.LockoutEnd.Value - DateTime.UtcNow;
                return $"Account is locked. Try again after " + $"{Math.Ceiling(remaining.TotalMinutes)} minutes.";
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
                    return "Account locked for 10 minutes " + "because of 3 failed login attempts.";
                }

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveAsync();
                var attemptsLeft = 3 - user.FailedLoginAttempts;
                return $"Invalid email or password. " + $"{attemptsLeft} attempt(s) remaining.";
            }

            // Successful login
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();

            // Generate JWT here
            var token = _jwtService.GenerateToken(user.Id, user.Email);
            return token;
        }

        public async Task<string> VerifyOtpAsync(VerifyOtpRequest model)
        {
            var user = (await _unitOfWork.Users.GetAllAsync()).FirstOrDefault(x => x.Email == model.Email);

            if (user == null)
                throw new Exception("User not found");

            if (user.LoginOtp != model.OTP)
                throw new Exception("Invalid OTP");

            if (user.OtpExpiry < DateTime.UtcNow)
                throw new Exception("OTP expired");

            user.LoginOtp = null;
            user.OtpExpiry = null;

            _unitOfWork.Users.Update(user);

            await _unitOfWork.SaveAsync();
            return _jwtService.GenerateToken(user.Id, user.Email);
        }

        public async Task<string> ForgotPassword(ForgotPasswordRequestDto model)
        {
            var user = (await _unitOfWork.Users.FindAsync(x => x.Email == model.Email)).FirstOrDefault();
            if (user == null)
            {
                return "If an account exists with this email address, you will receive a password reset link shortly.";
            }

            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            user.PasswordResetToken = token;
            user.PasswordResetTokenExpiry = DateTime.UtcNow.AddMinutes(15);

            _unitOfWork.Users.Update(user);

            await _unitOfWork.SaveAsync();
            return "Password reset token generated.";
        }

        public async Task<string> RestPassword(ResetPasswordRequestDto request)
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
    }
}
