using System.Security.Claims;
using Front.Models;
using Front.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, model.Username)],
            CookieAuthenticationDefaults.AuthenticationScheme);

        var properties = new AuthenticationProperties();
        properties.StoreTokens([new AuthenticationToken { Name = "access_token", Value = token }]);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            properties);

        return RedirectToAction("Index", "Patients");
    }
}
