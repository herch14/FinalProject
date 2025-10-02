using MediCore_SuperFinal.Data;
using MediCore_SuperFinal.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MediCore_SuperFinal.Controllers
{
    [Route("[controller]/[action]")]
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Find user in your custom User table
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login credentials");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()), // 👈 This is the fix
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // Sign in with cookie auth
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // Redirect based on role
            switch (user.Role)
            {
                case "Admin":
                    return RedirectToAction("Dashboard", "Admin");
                case "Ward-Admin":
                    return RedirectToAction("Dashboard", "WardAdmin");

                case "Nurse":
                    return RedirectToAction("NurseDashboard", "Nurse");

                case "Nursing-Sister":
                    return RedirectToAction("NursingSisterDashboard", "NursingSister");

                case "Doctor":
                    return RedirectToAction("DoctorDashboard", "Doctor");

                case "Consumable-Manager":
                    return RedirectToAction("ConsumableDashboard", "Consumable");

                case "Script-Manager":
                    return RedirectToAction("ScriptDashboard", "Script");

                default:
                    return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
