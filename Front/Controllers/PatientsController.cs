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

        PagedResult<PatientSummary> result = await patientApi.GetPatientsAsync(Math.Max(page, 1), pageSize, token, cancellationToken);
        return View(result);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        // TODO(séance 10): lire le jeton dans le cookie d'authentification
        // "Dev:Token" User secret temporaire
        string? token = configuration["Dev:Token"];

        PatientSummary patient = await patientApi.GetPatientAsync(id, token, cancellationToken);
        return View(patient);
    }
}
