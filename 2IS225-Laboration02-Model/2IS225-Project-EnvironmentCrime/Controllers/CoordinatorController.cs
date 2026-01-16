using _2IS225_Project_EnvironmentCrime.Extensions;
using _2IS225_Project_EnvironmentCrime.Models;
using _2IS225_Project_EnvironmentCrime.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace _2IS225_Project_EnvironmentCrime.Controllers;
public class CoordinatorController : Controller
{
    private readonly IRepository _repository;

    public CoordinatorController(IRepository respository)
    {
        _repository = respository;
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

    public ViewResult ReportCrime()
    {
        // Get the Errand object from TempData if it exists
        var errandJson = TempData["Errand"] as string;
        var errand = !string.IsNullOrEmpty(errandJson)
            ? JsonSerializer.Deserialize<Errand>(errandJson)
            : null;

        // Restore validation errors from TempData if they exist
        var errorsJson = TempData["Errors"] as string;
        if (!string.IsNullOrEmpty(errorsJson))
        {
            ModelState.DeserializeErrorsFromJson(errorsJson);
        }

        return View(errand);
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

    public ViewResult Thanks()
    {
        return View();
    }

    [HttpPost]
    public ViewResult Validate(Errand errand)
    {
        if (ModelState.IsValid)
        {
            return View(errand);
        }
        else
        {
            TempData["Errand"] = JsonSerializer.Serialize<Errand>(errand);
            TempData["Errors"] = ModelState.SerializeErrorsToJson();
            return View("ReportCrime");
        }
    }
}
