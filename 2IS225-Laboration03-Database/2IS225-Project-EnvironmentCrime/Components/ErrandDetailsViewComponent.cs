using _2IS225_Project_EnvironmentCrime.Models;
using Microsoft.AspNetCore.Mvc;

namespace _2IS225_Project_EnvironmentCrime.Components;

public class ErrandDetailsViewComponent : ViewComponent
{
    private readonly IRepository _repository;

    public ErrandDetailsViewComponent(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<IViewComponentResult> InvokeAsync(string id)
    {
        var errand = await _repository.GetErrandByRefNumberAsync(id);
        return View(errand);
    }
}
