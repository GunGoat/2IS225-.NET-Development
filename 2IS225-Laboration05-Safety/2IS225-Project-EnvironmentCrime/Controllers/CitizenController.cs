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

    /// <summary>
    /// Displays the Services information view.
    /// </summary>
    public ViewResult Services()
    {
        return View();
    }

    /// <summary>
    /// Displays the Frequently Asked Questions (FAQ) view.
    /// </summary>
    public ViewResult Faq()
    {
        return View();
    }

    /// <summary>
    /// Displays the Contact information view.
    /// </summary>
    public ViewResult Contact()
    {
        return View();
    }

    /// <summary>
    /// Validates the submitted errand and shows a confirmation view if valid;  
    /// otherwise, redirects back to the report form with validation errors.
    /// </summary>
    /// <param name="errand">The errand submitted by the user.</param>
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

    /// <summary>
    /// Finalizes the errand creation and displays a success view with the reference number.
    /// Redirects to home if session data is missing or invalid, or shows an error if creation fails.
    /// </summary>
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
        var success = await _repository.CreateErrandAsync(errand);

        // 4. Check if the errand was created successfully
        if (success)
        {
            // If successful, remove the session data and show reference number
            HttpContext.Session.Remove(SessionKeys.CitizenErrand);
            ViewBag.RefNumber = errand?.RefNumber;
            return View();
        }

        // 5. If errand creation failed inform the user
        return StatusCode(500, Messages.GenericError);
    }
}
