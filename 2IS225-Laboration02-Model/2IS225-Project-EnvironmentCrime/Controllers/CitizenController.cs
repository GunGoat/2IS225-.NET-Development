using _2IS225_Project_EnvironmentCrime.Extensions;
using _2IS225_Project_EnvironmentCrime.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace _2IS225_Project_EnvironmentCrime.Controllers;
public class CitizenController : Controller
{
    public ViewResult Services()
    {
        return View();
    }

    public ViewResult Faq()
    {
        return View();
    }

    public ViewResult Contact()
    {
        return View();
    }

    public ViewResult Thanks()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Validate(Errand errand, bool isSubmitted)
    {
        if (ModelState.IsValid)
        {
            return View(errand);
        }
        else
        {
            TempData["Errand"] = JsonSerializer.Serialize(errand);
            TempData["Errors"] = ModelState.SerializeErrorsToJson();
            return RedirectToAction("Index", "Home");
        }
    }
}
