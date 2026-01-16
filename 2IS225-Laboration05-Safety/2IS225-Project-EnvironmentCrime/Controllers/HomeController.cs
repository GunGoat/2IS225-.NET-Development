using _2IS225_Project_EnvironmentCrime.Extensions;
using _2IS225_Project_EnvironmentCrime.Infrastructure;
using _2IS225_Project_EnvironmentCrime.Models;
using _2IS225_Project_EnvironmentCrime.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace _2IS225_Project_EnvironmentCrime.Controllers;

public class HomeController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public HomeController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    /// <summary>
    /// The main view of the website.
    /// Displays a form for reporting a new errand.
    /// Restores form data and validation errors from session and TempData if available.
    /// </summary>
    public ViewResult Index()
    {
        var errand = HttpContext.Session.Get<Errand>(SessionKeys.CitizenErrand);

        var errorsJson = TempData[TempDataKeys.ModelStateErrorsJson] as string;
        if (!string.IsNullOrEmpty(errorsJson))
        {
            ModelState.DeserializeErrorsFromJson(errorsJson);
        }

        return View(errand);
    }

    /// <summary>
    /// Displays the login view.
    /// </summary>
    /// <param name="returnUrl">The URL to redirect to after successful login.</param>
    [HttpGet]
    public ViewResult Login(string returnUrl)
    {
        return View(new LoginViewModel() { ReturnUrl = returnUrl });
    }

    /// <summary>
    /// Handles user login.
    /// Validates credentials and redirects the user based on their assigned role.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel loginModel)
    {
        if (!ModelState.IsValid)
        {
            return View(loginModel);
        }

        var user = await _userManager.FindByNameAsync(loginModel.UserName!);
        if (user == null)
        {
            ModelState.AddModelError("", "Felaktigt användarnamn eller lösenord!");
            return View(loginModel);
        }

        await _signInManager.SignOutAsync();
        var result = await _signInManager.PasswordSignInAsync(user, loginModel.Password!, false, false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Felaktigt användarnamn eller lösenord!");
            return View(loginModel);
        }

        // Redirect based on role
        if (await _userManager.IsInRoleAsync(user, "Coordinator"))
            return Redirect(loginModel.ReturnUrl ?? "/Coordinator/StartCoordinator");

        if (await _userManager.IsInRoleAsync(user, "Investigator"))
            return Redirect(loginModel.ReturnUrl ?? "/Investigator/StartInvestigator");

        if (await _userManager.IsInRoleAsync(user, "Manager"))
            return Redirect(loginModel.ReturnUrl ?? "/Manager/StartManager");

        ModelState.AddModelError("", "Användaren saknar giltig roll. Om detta är ett misstag, vänligen kontakta administratör.");
        return View(loginModel);
    }

    /// <summary>
    /// Logs the user out and redirects to the specified return URL.
    /// </summary>
    /// <param name="returnUrl">The URL to redirect to after logout (defaults to root).</param>
    public async Task<RedirectResult> Logout(string returnUrl = "/")
    {
        await _signInManager.SignOutAsync();
        return Redirect(returnUrl);
    }

    /// <summary>
    /// Displays the access denied view and sets a return URL based on the user's role.
    /// </summary>
    public IActionResult AccessDenied()
    {
        string returnUrl;

        if (User.IsInRole("Manager"))
        {
            returnUrl = Url.Action("StartManager", "Manager");
        }
        else if (User.IsInRole("Coordinator"))
        {
            returnUrl = Url.Action("StartCoordinator", "Coordinator");
        }
        else if (User.IsInRole("Investigator"))
        {
            returnUrl = Url.Action("StartInvestigator", "Investigator");
        }
        else
        {
            returnUrl = Url.Action("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }
}
