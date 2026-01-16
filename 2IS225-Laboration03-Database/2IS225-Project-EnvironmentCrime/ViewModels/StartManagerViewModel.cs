using _2IS225_Project_EnvironmentCrime.Models;

namespace _2IS225_Project_EnvironmentCrime.ViewModels;

public class StartManagerViewModel
{
    public IEnumerable<ErrandStatus> ErrandStatuses { get; set; } = Enumerable.Empty<ErrandStatus>();
    public IEnumerable<Employee> Employees { get; set; } = Enumerable.Empty<Employee>();
    public IEnumerable<Errand> Errands { get; set; } = Enumerable.Empty<Errand>();
}
