
using _2IS225_Project_EnvironmentCrime.Models;
using Microsoft.AspNetCore.Mvc;

namespace _2IS225_Project_EnvironmentCrime.Components;

public class ErrandFormViewComponent : ViewComponent
{
    /// <summary>
    /// Displays an errand form with configurable form action and controller.
    /// </summary>
    /// <param name="errand">The errand model to bind to the form.</param>
    /// <param name="formAction">The name of the form's action method.</param>
    /// <param name="formController">The name of the form's controller.</param>
    public IViewComponentResult Invoke(Errand errand, string formAction, string formController)
    {
        ViewData["FormAction"] = formAction;
        ViewData["FormController"] = formController;
        return View("Default", errand);
    }
}
