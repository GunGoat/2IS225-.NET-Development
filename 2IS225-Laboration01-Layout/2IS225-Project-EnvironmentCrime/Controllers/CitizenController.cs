using Microsoft.AspNetCore.Mvc;

namespace _2IS225_Project_EnvironmentCrime.Controllers;
public class CitizenController : Controller
{
    public IActionResult Services()
    {
        return View();
    }
    public IActionResult Faq()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Thanks()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Validate()
    {
        return View();
    }
}
