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

        public AuthService(IUnitOfWork unitOfWork, IMapper mapper, IJwtService jwtService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _jwtService = jwtService;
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
            var user = await _unitOfWork.Users.GetByEmailAsync(model.Email);

            if (user == null)
                throw new Exception("Invalid Email");

            bool passwordValid = BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash);

            if (!passwordValid)
                throw new Exception("Invalid Password");

            return _jwtService.GenerateToken(user.Id, user.Email);

        }

        public Task<LoginResponse> VerifyOtpAsync(VerifyOtpRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
