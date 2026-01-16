using _2IS225_Project_EnvironmentCrime.Models;
using _2IS225_Project_EnvironmentCrime.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _2IS225_Project_EnvironmentCrime.Controllers;
public class ManagerController : Controller
{
    private readonly IRepository _repository;

    public ManagerController(IRepository repository)
    {
        _repository = repository;
    }

    public ViewResult CrimeManager(string id)
    {
        var viewmodel = new CrimeManagerViewModel
        {
            ErrandId = id,
            Employees = _repository.Employees
        };
        return View(viewmodel);
    }

    public ViewResult StartManager()
    {
        var viewModel = new StartManagerViewModel
        {
            Errands = _repository.Errands,
            Employees = _repository.Employees,
            ErrandStatuses = _repository.ErrandStatuses
        };
        return View(viewModel);
    }
}
