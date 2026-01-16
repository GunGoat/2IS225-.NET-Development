using _2IS225_Project_EnvironmentCrime.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Diagnostics;

namespace _2IS225_Project_EnvironmentCrime.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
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
