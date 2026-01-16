using _2IS225_Project_EnvironmentCrime.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace _2IS225_Project_EnvironmentCrime.ViewModels;

public class StartManagerViewModel
{
    public IEnumerable<ErrandStatus> ErrandStatuses { get; set; } = Enumerable.Empty<ErrandStatus>();
    public IEnumerable<Employee> Employees { get; set; } = Enumerable.Empty<Employee>();
    public IEnumerable<Errand> Errands { get; set; } = Enumerable.Empty<Errand>();

    // Selected filters
    public string? SelectedStatusId { get; set; }
    public string? SelectedEmployeeId { get; set; }
    public string? RefNumber { get; set; }

    // SelectList for tag helpers
    public SelectList StatusesSelectList => new SelectList(ErrandStatuses, "StatusId", "StatusName", SelectedStatusId);
    public SelectList EmployeesSelectList => new SelectList(Employees, "EmployeeId", "EmployeeName", SelectedEmployeeId);
}
