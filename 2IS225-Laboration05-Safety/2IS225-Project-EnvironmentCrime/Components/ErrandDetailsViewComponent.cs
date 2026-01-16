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

    /// <summary>
    /// Retrieves an errand by ID and displays its details in a view component.
    /// </summary>
    /// <param name="id">The ID of the errand to display.</param>
    public async Task<IViewComponentResult> InvokeAsync(int id)
    {
        var errand = await _repository.GetErrandByIdAsync(id);
        return View(errand);
    }
}
