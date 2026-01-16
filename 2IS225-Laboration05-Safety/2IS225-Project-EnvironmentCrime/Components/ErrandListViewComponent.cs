using _2IS225_Project_EnvironmentCrime.Models;
using Microsoft.AspNetCore.Mvc;

namespace _2IS225_Project_EnvironmentCrime.Components;

public class ErrandListViewComponent : ViewComponent
{
    private readonly IRepository _repository;

    public ErrandListViewComponent(IRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Displays a list of errands with associated status, department, and employee names.
    /// </summary>
    /// <param name="errands">The collection of errands to display.</param>
    /// <param name="linkAction">The name of the action method used for links in the list.</param>
    /// <param name="linkController">The name of the controller used for links in the list.</param>
    public IViewComponentResult Invoke(IEnumerable<Errand> errands, string linkAction, string linkController)
    {
        var errandsStatusIds = errands.Select(errand => errand.StatusId).Distinct();
        var deparmentsIds = errands.Select(errand => errand.DepartmentId).Distinct();
        var employeeIds = errands.Select(errand => errand.EmployeeId).Distinct();

        ViewData["ErrandStatusDictionary"] = _repository.ErrandStatuses
            .Where(status => errandsStatusIds.Contains(status.StatusId))
            .ToDictionary(errand => errand.StatusId, errand => errand.StatusName);

        ViewData["DepartmentDictionary"] = _repository.Departments
            .Where(department => deparmentsIds.Contains(department.DepartmentId))
            .ToDictionary(department => department.DepartmentId, department => department.DepartmentName);

        ViewData["EmployeeDictionary"] = _repository.Employees
            .Where(employee => employeeIds.Contains(employee.EmployeeId))
            .ToDictionary(employee => employee.EmployeeId, employee => employee.EmployeeName);

        ViewData["linkAction"] = linkAction;
        ViewData["linkController"] = linkController;

        return View("Default", errands);
    }
}
