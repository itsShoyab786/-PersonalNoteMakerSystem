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
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            await _api.PostAsync<object>("account/register", model);
            return RedirectToAction("Login");

        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var result = await _api.PostAsync<LoginResponse>("account/login", model);
            HttpContext.Session.SetString("Token", result.Token);
            return RedirectToAction("VerifyOtp", new { email = model.Email });
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("Token");
            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> VerifyOtp(OtpViewModel model)
        {
            var result = await _api.PostAsync<LoginResponse>("account/verify-otp", model);
            HttpContext.Session.SetString("Token", result.Token);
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
