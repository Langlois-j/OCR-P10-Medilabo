using System.Net;
using Front.Models;
using Front.Services;
using Microsoft.AspNetCore.Mvc;

namespace Front.Controllers;

public sealed class PatientsController(IPatientApiClient patientApi, IConfiguration configuration) : Controller
{
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        const int pageSize = 10;

        // TODO(séance 10): lire le jeton dans le cookie d'authentification
        // "Dev:Token" User scret temporaire
        string? token = configuration["Dev:Token"];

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
        // TODO(séance 10): lire le jeton dans le cookie d'authentification
        // "Dev:Token" User secret temporaire
        string? token = configuration["Dev:Token"];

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
