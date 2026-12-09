using Front.Models;
using Front.Services;
using Microsoft.AspNetCore.Mvc;

namespace Front.Controllers;

public sealed class AccountController(IAuthApiClient authApi) : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        ViewData["HideNavigation"] = true;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        ViewData["HideNavigation"] = true;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? token = await authApi.LoginAsync(model.Username, model.Password, cancellationToken);
        if (token is null)
        {
            ModelState.AddModelError(string.Empty, "Identifiants invalides.");
            return View(model);
        }

        // TODO(séance 10, étape 2/3): stocker le jeton dans le cookie d'authentification HttpOnly
        return RedirectToAction("Index", "Patients");
    }
}
