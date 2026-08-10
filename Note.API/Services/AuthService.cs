using AutoMapper;
using Notes.Core.Dtos;
using Notes.Core.Entities;
using Notes.Core.Interfaces.Repository;
using Notes.Core.Interfaces.Services;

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

            var user = (await _unitOfWork.Users.GetAllAsync()).FirstOrDefault(x => x.Email == model.Email);

            if (user == null)
                throw new Exception("Invalid email");

            bool valid = BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash);

            if (!valid)
                throw new Exception("Invalid password");

            var otp = new Random().Next(100000, 999999).ToString();
            user.LoginOtp = otp;
            user.OtpExpiry =
            DateTime.UtcNow.AddMinutes(5);
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();
            await _emailService.SendEmailAsync(user.Email, "Login OTP", $"Your OTP is {otp}");
            return "OTP sent successfully";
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
    }
}
