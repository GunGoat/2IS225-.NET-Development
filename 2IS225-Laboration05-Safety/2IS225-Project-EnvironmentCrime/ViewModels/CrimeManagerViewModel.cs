using _2IS225_Project_EnvironmentCrime.Models;

namespace _2IS225_Project_EnvironmentCrime.ViewModels;

public class CrimeManagerViewModel
{
    public int ErrandId { get; set; }
    public IEnumerable<Employee> Employees { get; set; } = Enumerable.Empty<Employee>();
}
