using _2IS225_Project_EnvironmentCrime.Infrastructure;
using _2IS225_Project_EnvironmentCrime.Models;
using _2IS225_Project_EnvironmentCrime.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _2IS225_Project_EnvironmentCrime.Controllers;
public class ManagerController : Controller
{
    private readonly IRepository _repository;

    public ManagerController(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> CrimeManager(int id)
    {
        var errand = await _repository.GetErrandByIdAsync(id);
        if(errand is null)
        {
            TempData[TempDataKeys.ErrorMessage] = $"Errand with ID '{id}' was not found.";
            return RedirectToAction("StartManager");
        }

        var viewmodel = new CrimeManagerViewModel
        {
            ErrandId = id,
            Employees = _repository.Employees.Where(employee => employee.DepartmentId == errand.DepartmentId)
        };
        return View(viewmodel);
    }

    public ViewResult StartManager()
    {
        var viewModel = new StartManagerViewModel
        {
            Errands = _repository.Errands,
            Employees = _repository.Employees,
            ErrandStatuses = _repository.ErrandStatuses
        };
        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateErrand(int errandId, string investigatorId, bool noAction, string reason)
    {
        const string NoActionStatus = "S_B";
        const string ReportedStatus = "S_A";

        var errand = await _repository.GetErrandByIdAsync(errandId);
        if (errand is null)
        {
            TempData[TempDataKeys.ErrorMessage] = $"Errand with ID '{errandId}' not found.";
            return RedirectToAction("StartManager");
        }

        if (noAction)
        {
            errand.StatusId = NoActionStatus;
            errand.EmployeeId = null;
            errand.InvestigatorInfo = string.IsNullOrWhiteSpace(reason)
                ? "Ingen kommentar"
                : reason;
        }
        else
        {
            var employee = await _repository.GetEmployeeByIdAsync(investigatorId);
            if (employee is null)
            {
                TempData[TempDataKeys.ErrorMessage] = string.IsNullOrWhiteSpace(investigatorId)
                    ? "Please select an employee."
                    : $"Employee with ID '{investigatorId}' not found.";
                return RedirectToAction("CrimeManager", new { id = errandId });
            }

            errand.StatusId = ReportedStatus;
            errand.EmployeeId = employee.EmployeeId;
        }

        var updatedErrand = await _repository.UpdateErrandAsync(errand);
        if (updatedErrand is not null)
        {
            return RedirectToAction("CrimeManager", new { id = errandId });
        }

        return StatusCode(500, "An error occurred while processing your request. Please try again later.");
    }
}
