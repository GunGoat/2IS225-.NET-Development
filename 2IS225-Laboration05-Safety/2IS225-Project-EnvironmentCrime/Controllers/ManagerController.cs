using _2IS225_Project_EnvironmentCrime.Infrastructure;
using _2IS225_Project_EnvironmentCrime.Models;
using _2IS225_Project_EnvironmentCrime.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace _2IS225_Project_EnvironmentCrime.Controllers;

[Authorize(Roles = "Manager")]
public class ManagerController : Controller
{
    private readonly IRepository _repository;

    public ManagerController(IRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Displays detailed information about the errand.
    /// Manager have access to the errands assigned to their department.
    /// </summary>
    /// <param name="id">The ID of the errand.</param>
    public async Task<IActionResult> CrimeManager(int id)
    {

        var errandExists = await _repository.ErrandExistsAsync(id);
        if(!errandExists)
        {
            TempData[TempDataKeys.ErrorMessage] = Messages.ErrandNotFound(id);
            return RedirectToAction("StartManager");
        }

        var departmentId = GetCurrentUserDepartmentId();
        var errandAssignedToDepartment = await _repository.IsErrandAssignedToDepartmentAsync(id, departmentId);
        if (!errandAssignedToDepartment)
        {
            return RedirectToAction("AccessDenied", "Home");
        }

        var viewmodel = new CrimeManagerViewModel
        {
            ErrandId = id,
            Employees = _repository.Employees
                .Where(employee => employee.DepartmentId == departmentId && employee.RoleTitle == "Investigator")
        };
        return View(viewmodel);
    }

    /// <summary>
    /// Displays a filtered list of errands.
    /// Managers have access to the errands assigned to them.
    /// </summary>
    /// <param name="statusId">Optional filter by errand status.</param>
    /// <param name="employeeId">Optional filter by assigned investigator (employee ID).</param>
    /// <param name="refNumber">Optional filter by reference number (partial match).</param>
    public ViewResult StartManager(string? statusId, string? employeeId, string? refNumber)
    {
        var departmentId = GetCurrentUserDepartmentId();
        var errands = _repository.Errands.Where(errand => errand.DepartmentId == departmentId);
        var employees = _repository.Employees.Where(employee => employee.DepartmentId == departmentId && employee.RoleTitle == "Investigator");
        var errandStatuses = _repository.ErrandStatuses;

        if (!string.IsNullOrWhiteSpace(statusId))
        {
            errands = errands.Where(e => e.StatusId == statusId);
        }

        if (!string.IsNullOrWhiteSpace(employeeId))
        {
            errands = errands.Where(e => e.EmployeeId == employeeId);
        }

        if (!string.IsNullOrWhiteSpace(refNumber))
        {
            errands = errands.Where(e => e.RefNumber!.Contains(refNumber));
        }

        var viewModel = new StartManagerViewModel
        {
            Errands = errands,
            Employees = employees,
            ErrandStatuses = errandStatuses,

            // Selected filters
            SelectedStatusId = statusId,
            SelectedEmployeeId = employeeId,
            RefNumber = refNumber
        };
        return View(viewModel);
    }

    /// <summary>
    /// Updates the investigator and status assigned to an errand.
    /// Validates the errand saving changes.
    /// </summary>
    /// <param name="errandId">The ID of the errand to update.</param>
    /// <param name="investigatorId">The ID of the investigator to assign (if applicable).</param>
    /// <param name="noAction">True if no action should be taken on the errand.</param>
    /// <param name="reason">Optional reason provided when no action is selected.</param>
    [HttpPost]
    public async Task<IActionResult> UpdateErrand(int errandId, string investigatorId, bool noAction, string reason)
    {
        const string NoActionStatus = "S_B";
        const string ReportedStatus = "S_A";

        if (!noAction && string.IsNullOrWhiteSpace(investigatorId))
        {
            return RedirectToAction("CrimeManager", new { id = errandId });
        }

        var errand = await _repository.GetErrandByIdAsync(errandId);
        if (errand is null)
        {
            TempData[TempDataKeys.ErrorMessage] = Messages.ErrandNotFound(errandId);
            return RedirectToAction("StartManager");
        }

        if (noAction)
        {
            errand.StatusId = NoActionStatus;
            errand.EmployeeId = null;
            errand.InvestigatorInfo = string.IsNullOrWhiteSpace(reason) ? "Ingen kommentar" : reason;
        }
        else
        {
            var employeeExists = await _repository.EmployeeExistsAsync(investigatorId);
            if (!employeeExists)
            {
                TempData[TempDataKeys.ErrorMessage] = Messages.EmployeeNotAllowed(investigatorId);
                return RedirectToAction("CrimeManager", new { id = errandId });
            }

            var employee = await _repository.GetEmployeeByIdAsync(investigatorId);
            var employeeFromSameDepartment = employee?.DepartmentId == GetCurrentUserDepartmentId();
            var employeeIsInvestigator = employee?.RoleTitle == "Investigator";
            if (!employeeFromSameDepartment || !employeeIsInvestigator)
            {
                TempData[TempDataKeys.ErrorMessage] = Messages.EmployeeNotAllowed(investigatorId);
                return RedirectToAction("CrimeManager", new { id = errandId });
            }

            errand.StatusId = ReportedStatus;
            errand.EmployeeId = investigatorId;
        }

        var success = await _repository.UpdateErrandAsync(errand);
        if (!success)
        {
            TempData[TempDataKeys.ErrorMessage] = Messages.ErrandDbSaveFailed;
        }

        return RedirectToAction("CrimeManager", new { id = errandId });
    }

    #region Helper Methods
    /// <summary>
    /// Retrieves the current user's DepartmentId.
    /// </summary>
    /// <returns>DepartmentId, or <c>null</c> if not available.</returns>
    private string? GetCurrentUserDepartmentId()
    {
        var employeeId = User.Identity?.Name;
        if (string.IsNullOrEmpty(employeeId))
            return null;

        return _repository.Employees
            .FirstOrDefault(e => e.EmployeeId == employeeId)?.DepartmentId;
    }
    #endregion
}
