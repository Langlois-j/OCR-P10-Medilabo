using System.Net;
using Front.Models;
using Front.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace Front.Controllers;

[Authorize]
public sealed class PatientsController(IPatientApiClient patientApi) : Controller
{
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        const int pageSize = 10;

        string? token = await HttpContext.GetTokenAsync("access_token");

        try
        {
            PagedResult<PatientSummary> result = await patientApi.GetPatientsAsync(Math.Max(page, 1), pageSize, token, cancellationToken);
            return View(result);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            return AuthenticationRequiredPage();
        }
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        string? token = await HttpContext.GetTokenAsync("access_token");

        try
        {
            PatientSummary? patient = await patientApi.GetPatientAsync(id, token, cancellationToken);
            return patient is null
                ? StatusPage(StatusCodes.Status404NotFound, "Patient introuvable", "Aucun patient ne correspond à cet identifiant.")
                : View(patient);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            return AuthenticationRequiredPage();
        }
    }

    private ViewResult AuthenticationRequiredPage()
    {
        ViewData["HideNavigation"] = true;
        return StatusPage(StatusCodes.Status401Unauthorized, "Authentification requise", "Votre session a expiré.");
    }

    private ViewResult StatusPage(int statusCode, string title, string message)
    {
        Response.StatusCode = statusCode;
        ViewData["Title"] = title;
        ViewData["Message"] = message;
        return View("StatusMessage");
    }
}
