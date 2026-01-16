using Microsoft.AspNetCore.Mvc;

namespace _2IS225_Project_EnvironmentCrime.Controllers;
public class InvestigatorController : Controller
{
    public IActionResult CrimeInvestigator()
    {
        return View();
    }

    public IActionResult StartInvestigator()
    {
        return View();
    }
}
