using _2IS225_Project_EnvironmentCrime.Extensions;
using _2IS225_Project_EnvironmentCrime.Infrastructure;
using _2IS225_Project_EnvironmentCrime.Models;
using _2IS225_Project_EnvironmentCrime.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;

namespace _2IS225_Project_EnvironmentCrime.Controllers;
public class CoordinatorController : Controller
{
    private readonly IRepository _repository;
    private readonly string _municipalityDepartmentId = "D00";

    public CoordinatorController(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> CrimeCoordinator(int id)
    {
        var errand = await _repository.GetErrandByIdAsync(id);
        if (errand is null)
        {
            TempData[TempDataKeys.ErrorMessage] = $"Errand with ID '{id}' was not found.";
            return RedirectToAction("StartCoordinator");
        }

        var viewmodel = new CrimeCoordinatorViewModel
        {
            ErrandId = id,
            Departments = _repository.Departments
                .Where(department => department.DepartmentId != _municipalityDepartmentId), // All departments but "Småstad Kommun"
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

        var errorsJson = TempData[TempDataKeys.ModelStateErrorsJson] as string;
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
            TempData[TempDataKeys.ModelStateErrorsJson] = ModelState.SerializeErrorsToJson();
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
            TempData[TempDataKeys.ModelStateErrorsJson] = ModelState.SerializeErrorsToJson();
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

    [HttpPost]
    public async Task<IActionResult> UpdateErrand(int errandId, string departmentId)
    {
        var errand = await _repository.GetErrandByIdAsync(errandId);
        var department = await _repository.GetDepartmentByIdAsync(departmentId);

        if (errand is null)
        {
            TempData[TempDataKeys.ErrorMessage] = $"Errand with errandId '{errandId}' not found.";
            return RedirectToAction("StartCoordinator");
        }
        if (department is null)
        {
            TempData[TempDataKeys.ErrorMessage] = string.IsNullOrEmpty(departmentId) 
                ? $"Please select a department."
                : $"Department with ID '{departmentId}' not found.";
            return RedirectToAction("CrimeCoordinator", new { id = errandId });
        }
        if(departmentId == _municipalityDepartmentId)
        {
            TempData[TempDataKeys.ErrorMessage] = $"Department '{department.DepartmentName}' can't be assigned to an errand.";
            return RedirectToAction("CrimeCoordinator", new { id = errandId });
        }

        errand.DepartmentId = department.DepartmentId;

        var updatedErrand = await _repository.UpdateErrandAsync(errand);
        if (updatedErrand is not null)
        {
            return RedirectToAction("CrimeCoordinator", new { id = errandId });
        }

        return StatusCode(500, "An error occurred while processing your request. Please try again later.");
    }
}
