using _2IS225_Project_EnvironmentCrime.Extensions;
using _2IS225_Project_EnvironmentCrime.Infrastructure;
using _2IS225_Project_EnvironmentCrime.Models;
using _2IS225_Project_EnvironmentCrime.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace _2IS225_Project_EnvironmentCrime.Controllers;
public class CoordinatorController : Controller
{
    private readonly IRepository _repository;

    public CoordinatorController(IRepository repository)
    {
        _repository = repository;
    }

    public ViewResult CrimeCoordinator(string id)
    {
        var viewmodel = new CrimeCoordinatorViewModel
        {
            ErrandId = id,
            Departments = _repository.Departments,
        };
        return View(viewmodel);
    }

    public ViewResult StartCoordinator()
    {
        var viewModel = new StartCoordinatorViewModel
        {
            Errands = _repository.Errands,
            Departments = _repository.Departments,
            ErrandStatuses = _repository.ErrandStatuses
        };
        return View(viewModel);
    }

    public ViewResult ReportCrime()
    {
        var errand = HttpContext.Session.Get<Errand>(SessionKeys.CoordinatorErrand);

        var errorsJson = TempData["Errors"] as string;
        if (!string.IsNullOrEmpty(errorsJson))
        {
            ModelState.DeserializeErrorsFromJson(errorsJson);
        }

        return View(errand);
    }

    [HttpPost]
    public IActionResult Validate(Errand errand)
    {
        HttpContext.Session.Set<Errand>(SessionKeys.CoordinatorErrand, errand);
        if (ModelState.IsValid)
        {
            return View(errand);
        }
        else
        {
            TempData["Errors"] = ModelState.SerializeErrorsToJson();
            return RedirectToAction("ReportCrime");
        }
    }

    public async Task<IActionResult> Thanks()
    {
        var errand = HttpContext.Session.Get<Errand>(SessionKeys.CoordinatorErrand);

        // 1. Check if session data is missing (expired or user navigated here directly without form data)
        if (errand == null)
        {
            return RedirectToAction("Index", "Home");
        }

        // 2. Check if the model is valid (user navigated here directly after an initial failed validation)
        if (!TryValidateModel(errand))
        {
            TempData["Errors"] = ModelState.SerializeErrorsToJson();
            return RedirectToAction("Index", "Home", errand);
        }

        // 3. Attempt to create the errand in the database
        errand = await _repository.CreateErrandAsync(errand);

        // 4. Check if the errand was created successfully
        if (errand is not null)
        {
            // If successful, remove the session data and show reference number
            HttpContext.Session.Remove(SessionKeys.CoordinatorErrand);
            ViewBag.RefNumber = errand?.RefNumber;
            return View();
        }

        // 5. If errand creation failed inform the user
        return StatusCode(500, "An error occurred while processing your request. Please try again later.");
    }
}
