using _2IS225_Project_EnvironmentCrime.Models;
using _2IS225_Project_EnvironmentCrime.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Threading.Tasks;

namespace _2IS225_Project_EnvironmentCrime.Controllers;
public class InvestigatorController : Controller
{
    private readonly IRepository _repository;

    public InvestigatorController(IRepository repository)
    {
        _repository = repository;
    }

    public ViewResult CrimeInvestigator(string id)
    {
        var viewmodel = new CrimeInvestigatorViewModel
        {
            ErrandId = id,
            ErrandStatuses = _repository.ErrandStatuses
        };
        return View(viewmodel);
    }

    public ViewResult StartInvestigator()
    {
        var viewModel = new StartInvestigatorViewModel
        {
            Errands = _repository.Errands,
            ErrandStatuses = _repository.ErrandStatuses
        };
        return View(viewModel);
    }
}
