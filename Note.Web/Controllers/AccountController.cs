using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Note.Web.Models;
using Note.Web.Services;

namespace Note.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiClient _api;
        public AccountController(ApiClient api)
        {
            _api = api;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            await _api.PostAsync<object>("auth/register", model, requiresAuth: false);
            return RedirectToAction("Login");

        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please enter valid login details.";
                return View(model);
            }

            var result = await _api.PostAsync<ApiResponse<LoginResponse>>("auth/login", model, requiresAuth: false);
            if (!result.Success)
            {
                TempData["Error"] = result.Message ?? "Invalid email or password.";
                return View(model);
            }
            TempData["Success"] = "OTP sent successfully.";
            return RedirectToAction("VerifyOtp", new { email = model.Email });
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("Token");
            return RedirectToAction("Login");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult VerifyOtp(string email)
        {
            var model = new OtpViewModel
            {
                Email = email
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyOtp(OtpViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _api.PostAsync<LoginResponse>("auth/verify-otp", model, requiresAuth: false);
            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                return View(model);
            }
            HttpContext.Session.SetString("Token", result?.Data?.Token);
            return RedirectToAction("Index", "Notes");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _api.PostAsync<ApiResponse<object>>("auth/forgot-password", model, requiresAuth: false);
            TempData["Success"] = "If the email exists, a password reset link has been sent.";

            return RedirectToAction("Login");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string email, string token)
        {
            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _api.PostAsync<ApiResponse<object>>("auth/reset-password", model);
            TempData["Success"] = "Your password has been reset successfully.";
            return RedirectToAction("Login");
        }
    }
}
