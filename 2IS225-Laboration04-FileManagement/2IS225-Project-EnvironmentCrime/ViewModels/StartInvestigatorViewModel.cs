using _2IS225_Project_EnvironmentCrime.Models;

namespace _2IS225_Project_EnvironmentCrime.ViewModels;

public class StartInvestigatorViewModel
{
    public IEnumerable<ErrandStatus> ErrandStatuses { get; set; } = Enumerable.Empty<ErrandStatus>();
    public IEnumerable<Errand> Errands { get; set; } = Enumerable.Empty<Errand>();
}
