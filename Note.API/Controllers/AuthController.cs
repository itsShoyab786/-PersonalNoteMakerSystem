using Microsoft.AspNetCore.Mvc;
using Notes.Core.Dtos.RequestDtos;
using Notes.Core.Interfaces.Services;

namespace Note.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest model)
        {
            var result = await _authService.Register(model);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            var token = await _authService.LoginAsync(model);

            return Ok(new
            {
                token
            });
        }
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpRequest model)
        {
            var token = await _authService.VerifyOtpAsync(model);
            return Ok(new
            {
                token
            });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordRequestDto request)
        {
            var result = await _authService.ForgotPassword(request);
            return Ok(new
            {
                message = result
            });
        }

    }
}
