using _2IS225_Project_EnvironmentCrime.Models;

namespace _2IS225_Project_EnvironmentCrime.ViewModels;

public class CrimeInvestigatorViewModel
{
    public string ErrandId { get; set; } = string.Empty;
    public IEnumerable<ErrandStatus> ErrandStatuses { get; set; } = Enumerable.Empty<ErrandStatus>();
}
