using _2IS225_Project_EnvironmentCrime.Extensions;
using _2IS225_Project_EnvironmentCrime.Infrastructure;
using _2IS225_Project_EnvironmentCrime.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace _2IS225_Project_EnvironmentCrime.Controllers;
public class CitizenController : Controller
{
    private readonly IRepository _repository;

    public CitizenController(IRepository repository)
    {
        _repository = repository;
    }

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

    [HttpPost]
    public IActionResult Validate(Errand errand, bool isSubmitted)
    {
        HttpContext.Session.Set<Errand>(SessionKeys.CitizenErrand, errand);
        if (ModelState.IsValid)
        {
            return View(errand);
        }
        else
        {
            TempData[TempDataKeys.ModelStateErrorsJson] = ModelState.SerializeErrorsToJson();
            return RedirectToAction("Index", "Home");
        }
    }

    public async Task<IActionResult> Thanks()
    {
        var errand = HttpContext.Session.Get<Errand>(SessionKeys.CitizenErrand);

        // 1. Check if session data is missing (expired or user navigated here directly without form data)
        if (errand == null)
        {
            return RedirectToAction("Index", "Home");
        }

        // 2. Check if the model is valid (user navigated here directly after an initial failed validation)
        if (!TryValidateModel(errand))
        {
            TempData[TempDataKeys.ModelStateErrorsJson] = ModelState.SerializeErrorsToJson();
            return RedirectToAction("Index", "Home", errand);
        }

        // 3. Attempt to create the errand in the database
        errand = await _repository.CreateErrandAsync(errand);

        // 4. Check if the errand was created successfully
        if (errand is not null)
        {
            // If successful, remove the session data and show reference number
            HttpContext.Session.Remove(SessionKeys.CitizenErrand);
            ViewBag.RefNumber = errand?.RefNumber;
            return View();
        }

        // 5. If errand creation failed inform the user
        return StatusCode(500, "An error occurred while processing your request. Please try again later.");
    }
}
