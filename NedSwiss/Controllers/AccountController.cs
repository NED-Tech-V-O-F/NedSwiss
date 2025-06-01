using Microsoft.AspNetCore.Mvc;
using NedSwiss.Core.Models.ViewModels.Account;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.DTOs;

namespace NedSwiss.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var loginDto = new LoginDto
                {
                    Email = model.Email,
                    Password = model.Password
                };

                var authResult = await _authService.LoginAsync(loginDto);
                if (authResult.IsAuthenticated)
                {
                    // Set JWT in cookie
                    HttpContext.Response.Cookies.Append("jwt", authResult.Token, new CookieOptions { HttpOnly = true });

                    // Set session variables
                    HttpContext.Session.SetString("employee_name", authResult.Name); // or use user name if available
                    HttpContext.Session.SetString("employee_id", authResult.Id.ToString()); // or use user name if available
                    var roles = authResult.Roles ?? new List<string>();
                    HttpContext.Session.SetString("employee_roles", string.Join(",", roles));


                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    // Instead of ModelState, use ViewData for the general error message
                    ViewData["ErrorMessage"] = authResult.Message ?? "Invalid login attempt. Please check your email and password.";
                }
            }

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            // Remove session variables
            HttpContext.Session.Remove("employee_role");
            HttpContext.Session.Remove("employee_name");

            // Remove JWT cookie
            if (HttpContext.Request.Cookies.ContainsKey("jwt"))
            {
                HttpContext.Response.Cookies.Delete("jwt");
            }

            // Optionally sign out from Identity if used
            // await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");
        }

    }
}
