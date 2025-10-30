using System.Diagnostics;
using MediCore_SuperFinal.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediCore_SuperFinal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult FAQ()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public IActionResult Contact(string returnUrl = null)
        {
            ViewBag.ReferrerUrl = returnUrl ?? Url.Action("FAQ", "Home");
            return View(new ContactViewModel { ReferrerUrl = ViewBag.ReferrerUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Here you would typically send the email or save to database
                // For now, we'll just redirect with a success message
                TempData["SuccessMessage"] = "Your message has been sent successfully. The system administrator will contact you shortly.";

                return Redirect(model.ReferrerUrl ?? Url.Action("FAQ", "Home"));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while sending your message. Please try again.");
                return View(model);
            }
        }
    }
}
