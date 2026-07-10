using Lamasat.Application.DTOs.Seller;
using Lamasat.Application.DTOs.User;
using Lamasat.Application.Interfaces.IService;
using Lamasat.Application.Interfaces.Services;
using Lamasat_MVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Lamasat_MVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly ISellerService _sellerService;

        public AuthController(
            IAuthService authService,
            IUserService userService,
            ISellerService sellerService)
        {
            _authService = authService;
            _userService = userService;
            _sellerService = sellerService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null) {
            if (!ModelState.IsValid) {
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }
            try {
                var loginDto = new LoginDto {
                    Email = model.Email,
                    Password = model.Password
                };

                var response = await _authService.LoginAsync(loginDto);
                if (response.User != null && !response.User.IsActive) {
                    ModelState.AddModelError("", "Your account has been suspended by an administrator.");
                    ViewBag.ReturnUrl = returnUrl;
                    return View(model);
                }

                // 3. Complete authentication if active
                await SignInUserAsync(response.User, response.Token);

                TempData["Success"] = $"Welcome back, {response.User.FirstName}!";

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            } catch (Exception ex) {
                ModelState.AddModelError("", ex.Message);
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model) {
            if (!ModelState.IsValid)
                return View(model);

            try {
                var registerDto = new RegisterDto {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    Password = model.Password,
                    PhoneNo = model.PhoneNo,
                    Address = model.Address,
                    Role = model.SelectedRole switch {
                        "Seller" => "Seller",
                        "Seeker" => "Seeker",
                        _ => "Buyer"
                    }
                };
                var user = await _authService.RegisterAsync(registerDto);

                // 3. Sign the user session in cleanly
                await SignInUserAsync(user, null);

                TempData["Success"] = "Registration successful! Welcome to Lamasat!";
                return RedirectToAction("Index", "Home");
            } catch (Exception ex) {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [Route("Auth/Logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            TempData["Success"] = "Logged out successfully!";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        private async Task SignInUserAsync(UserDto user, string? token)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role ?? "Buyer"),
                new Claim("UserId", user.UserId.ToString())
            };

            if (!string.IsNullOrEmpty(token))
                claims.Add(new Claim("AccessToken", token));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTime.UtcNow.AddDays(7)
                });
        }
    }
}