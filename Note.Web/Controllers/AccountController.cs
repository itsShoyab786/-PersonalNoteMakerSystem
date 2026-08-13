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
                return View(model);
            }

            var result = await _api.PostAsync<LoginResponse>("auth/login", model, requiresAuth: false);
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
                Email = "mujahidmohammad730@gmail.com"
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
            HttpContext.Session.SetString("Token", result!.Token);
            return RedirectToAction("Index", "Notes");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _api.PostAsync<ApiResponse<object>>("account/forgot-password", model);
            TempData["Success"] = "If the email exists, a password reset link has been sent.";

            return RedirectToAction("Login");
        }

        [HttpGet]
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
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _api.PostAsync<ApiResponse<object>>("account/reset-password", model);
            TempData["Success"] = "Your password has been reset successfully.";
            return RedirectToAction("Login");
        }
    }
}
