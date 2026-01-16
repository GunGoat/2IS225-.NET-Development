using _2IS225_Project_EnvironmentCrime.Models;

namespace _2IS225_Project_EnvironmentCrime.ViewModels;

public class CrimeCoordinatorViewModel
{
    public int ErrandId { get; set; }
    public IEnumerable<Department> Departments { get; set; } = Enumerable.Empty<Department>();
}
