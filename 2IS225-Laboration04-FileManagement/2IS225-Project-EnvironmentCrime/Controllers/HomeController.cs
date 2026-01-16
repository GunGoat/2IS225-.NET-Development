using _2IS225_Project_EnvironmentCrime.Extensions;
using _2IS225_Project_EnvironmentCrime.Infrastructure;
using _2IS225_Project_EnvironmentCrime.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Diagnostics;
using System.Text.Json;

namespace _2IS225_Project_EnvironmentCrime.Controllers
{
    public class HomeController : Controller
    {
        public ViewResult Index()
        {
            var errand = HttpContext.Session.Get<Errand>(SessionKeys.CitizenErrand);

            var errorsJson = TempData[TempDataKeys.ModelStateErrorsJson] as string;
            if (!string.IsNullOrEmpty(errorsJson))
            {
                ModelState.DeserializeErrorsFromJson(errorsJson);
            }

            return View(errand);
        }

        [HttpGet]
        public ViewResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string user, string password, string role)
        {
            // TODO: Replace with actual role based login later in the assignment 5 
            switch (role)
            {
                case "Manager":
                case "Coordinator":
                case "Investigator":
                    return RedirectToAction($"Start{role}", role);

                default:
                    return BadRequest();
            }
        }

        public IActionResult Logout()
        {
            return RedirectToAction($"Login", "Home");
        }
    }
}
