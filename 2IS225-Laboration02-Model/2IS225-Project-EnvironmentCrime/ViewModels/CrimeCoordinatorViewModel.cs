using _2IS225_Project_EnvironmentCrime.Models;

namespace _2IS225_Project_EnvironmentCrime.ViewModels;

public class CrimeCoordinatorViewModel
{
    public string ErrandId { get; set; } = string.Empty;
    public IEnumerable<Department> Departments { get; set; } = Enumerable.Empty<Department>();
}
