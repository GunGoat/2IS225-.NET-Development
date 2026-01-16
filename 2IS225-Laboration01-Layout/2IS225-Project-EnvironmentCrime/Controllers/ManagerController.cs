using Microsoft.AspNetCore.Mvc;

namespace _2IS225_Project_EnvironmentCrime.Controllers;
public class ManagerController : Controller
{
    public IActionResult CrimeManager()
    {
        return View();
    }

    public IActionResult StartManager()
    {
        return View();
    }
}
