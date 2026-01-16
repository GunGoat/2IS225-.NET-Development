using _2IS225_Project_EnvironmentCrime.Models;

namespace _2IS225_Project_EnvironmentCrime.ViewModels;

public class StartCoordinatorViewModel
{
    public IEnumerable<ErrandStatus> ErrandStatuses { get; set; } = Enumerable.Empty<ErrandStatus>();
    public IEnumerable<Department> Departments { get; set; } = Enumerable.Empty<Department>();
    public IEnumerable<Errand> Errands { get; set; } = Enumerable.Empty<Errand>();
}
