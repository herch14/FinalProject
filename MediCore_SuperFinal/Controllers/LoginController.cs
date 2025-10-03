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
        public async Task<IActionResult> Login(LoginViewModel model, string Role, string returnUrl = null)
        {
            return await HandleLogin(model, returnUrl, Role);
        }

        // Role-specific login actions
        [HttpPost]
        public async Task<IActionResult> DoctorLogin(LoginViewModel model)
        {
            return await HandleLogin(model, role: "Doctor");
        }

        [HttpPost]
        public async Task<IActionResult> NurseLogin(LoginViewModel model)
        {
            return await HandleLogin(model, role: "Nurse");
        }

        [HttpPost]
        public async Task<IActionResult> NursingSisterLogin(LoginViewModel model)
        {
            return await HandleLogin(model, role: "Nursing-Sister");
        }

        [HttpPost]
        public async Task<IActionResult> AdminLogin(LoginViewModel model)
        {
            return await HandleLogin(model, role: "Admin");
        }

        [HttpPost]
        public async Task<IActionResult> WardAdminLogin(LoginViewModel model)
        {
            return await HandleLogin(model, role: "Ward-Admin");
        }

        [HttpPost]
        public async Task<IActionResult> ScriptManagerLogin(LoginViewModel model)
        {
            return await HandleLogin(model, role: "Script-Manager");
        }

        [HttpPost]
        public async Task<IActionResult> ConsumableManagerLogin(LoginViewModel model)
        {
            return await HandleLogin(model, role: "Consumable-Manager");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // Shared login logic
        private async Task<IActionResult> HandleLogin(LoginViewModel model, string returnUrl = null, string role = null)
        {
            if (!ModelState.IsValid)
                return View("Login", model);

            // Check for user with optional role filter
            var userQuery = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(role))
            {
                userQuery = userQuery.Where(u => u.Role == role);
            }

            var user = await userQuery.FirstOrDefaultAsync(u => u.Email == model.Email && u.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login credentials or role");
                return View("Login", model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // Redirect based on role
            return role switch
            {
                "Admin" => RedirectToAction("Dashboard", "Admin"),
                "Ward-Admin" => RedirectToAction("Dashboard", "WardAdmin"),
                "Nurse" => RedirectToAction("NurseDashboard", "Nurse"),
                "Nursing-Sister" => RedirectToAction("NursingSisterDashboard", "NursingSister"),
                "Doctor" => RedirectToAction("DoctorDashboard", "Doctor"),
                "Consumable-Manager" => RedirectToAction("ConsumableDashboard", "Consumable"),
                "Script-Manager" => RedirectToAction("ScriptDashboard", "Script"),
                _ => RedirectToAction("Index", "Home"),
            };
        }
    }
}
