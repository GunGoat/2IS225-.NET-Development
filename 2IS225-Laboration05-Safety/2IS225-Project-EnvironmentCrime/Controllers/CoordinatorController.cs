using _2IS225_Project_EnvironmentCrime.Extensions;
using _2IS225_Project_EnvironmentCrime.Infrastructure;
using _2IS225_Project_EnvironmentCrime.Models;
using _2IS225_Project_EnvironmentCrime.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace _2IS225_Project_EnvironmentCrime.Controllers;

[Authorize(Roles = "Coordinator")]
public class CoordinatorController : Controller
{
    private readonly IRepository _repository;

    public CoordinatorController(IRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Displays detailed information about the errand.
    /// Coordinators have access to all errands.
    /// </summary>
    /// <param name="id">The ID of the errand.</param>
    public async Task<IActionResult> CrimeCoordinator(int id)
    {
        var errandExists = await _repository.ErrandExistsAsync(id);
        if (!errandExists)
        {
            TempData[TempDataKeys.ErrorMessage] = Messages.ErrandNotFound(id);
            return RedirectToAction("StartCoordinator");
        }

        var selectableDepartments = _repository.Departments.Skip(1); // All departments but "Småstad Kommun"
        var viewmodel = new CrimeCoordinatorViewModel
        {
            ErrandId = id,
            Departments = selectableDepartments, 
        };
        return View(viewmodel);
    }

    /// <summary>
    /// Displays a filtered list of errands.
    /// Coordinators have access to all errands.
    /// </summary>
    /// <param name="statusId">Optional status filter.</param>
    /// <param name="departmentId">Optional department filter.</param>
    /// <param name="refNumber">Optional filter by reference number (partial match).</param>
    public ViewResult StartCoordinator(string? statusId, string? departmentId, string? refNumber)
    {
        var errands = _repository.Errands;
        var departments = _repository.Departments.Skip(1); // All departments but "Småstad Kommun"
        var errandStatuses = _repository.ErrandStatuses;

        if (!string.IsNullOrWhiteSpace(statusId))
        {
            errands = errands.Where(e => e.StatusId == statusId);
        }

        if (!string.IsNullOrWhiteSpace(departmentId))
        {
            errands = errands.Where(e => e.DepartmentId == departmentId);
        }

        if (!string.IsNullOrWhiteSpace(refNumber))
        {
            errands = errands.Where(e => e.RefNumber!.Contains(refNumber));
        }

        var viewModel = new StartCoordinatorViewModel
        {
            Errands = errands,
            Departments = departments,
            ErrandStatuses = errandStatuses,

            // Selected filters
            SelectedStatusId = statusId,
            SelectedDepartmentId = departmentId,
            RefNumber = refNumber
        };
        return View(viewModel);
    }

    /// <summary>
    /// Displays a form for reporting a new errand.
    /// Restores form data and validation errors from session and TempData if available.
    /// </summary>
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

    /// <summary>
    /// Validates the submitted errand and shows a confirmation view if valid;  
    /// otherwise, redirects back to the report form with validation errors.
    /// </summary>
    /// <param name="errand">The errand submitted by the user.</param>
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

    /// <summary>
    /// Finalizes the errand creation and displays a success view with the reference number.
    /// Redirects to ReportCrime if session data is missing or invalid, or shows an error if creation fails.
    /// </summary>
    public async Task<IActionResult> Thanks()
    {
        var errand = HttpContext.Session.Get<Errand>(SessionKeys.CoordinatorErrand);

        // 1. Check if session data is missing (expired or user navigated here directly without form data)
        if (errand == null)
        {
            return RedirectToAction("ReportCrime", "Coordinator");
        }

        // 2. Check if the model is valid (user navigated here directly after an initial failed validation)
        if (!TryValidateModel(errand))
        {
            TempData[TempDataKeys.ModelStateErrorsJson] = ModelState.SerializeErrorsToJson();
            return RedirectToAction("ReportCrime", "Coordinator", errand);
        }

        // 3. Attempt to create the errand in the database
        var success = await _repository.CreateErrandAsync(errand);

        // 4. Check if the errand was created successfully
        if (success)
        {
            // If successful, remove the session data and show reference number
            HttpContext.Session.Remove(SessionKeys.CoordinatorErrand);
            ViewBag.RefNumber = errand?.RefNumber;
            return View();
        }

        // 5. If errand creation failed inform the user
        return StatusCode(500, Messages.GenericError);
    }

    /// <summary>
    /// Updates the department assigned to an errand.
    /// Validates the errand saving changes.
    /// </summary>
    /// <param name="errandId">The ID of the errand to update.</param>
    /// <param name="departmentId">The ID of the department to assign.</param>
    [HttpPost]
    public async Task<IActionResult> UpdateErrand(int errandId, string departmentId)
    {

        if (string.IsNullOrWhiteSpace(departmentId))
            return RedirectToAction("CrimeCoordinator", new { id = errandId });

        var errand = await _repository.GetErrandByIdAsync(errandId);
        if (errand is null)
        {
            TempData[TempDataKeys.ErrorMessage] = Messages.ErrandNotFound(errandId);
            return RedirectToAction("StartCoordinator");
        }

        var departmentExists = await _repository.DepartmentExistsAsync(departmentId);
        var isMuncipalitDepartmentId = departmentId == "D00";
        if (isMuncipalitDepartmentId || !departmentExists)
        {
            TempData[TempDataKeys.ErrorMessage] = Messages.DepartmentNotAllowed(departmentId);
            return RedirectToAction("CrimeCoordinator", new { id = errandId });
        }

        errand.DepartmentId = departmentId;
        var success = await _repository.UpdateErrandAsync(errand);
        if (!success)
        {
            TempData[TempDataKeys.ErrorMessage] = Messages.ErrandDbSaveFailed;
        }

        return RedirectToAction("CrimeCoordinator", new { id = errandId });
    }
}
