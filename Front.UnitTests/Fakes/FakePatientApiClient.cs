using Front.Models;
using Front.Services;

namespace Front.UnitTests.Fakes;

public sealed class FakePatientApiClient : IPatientApiClient
{
    public Func<PagedResult<PatientSummary>> OnGetPatients { get; set; } =
        () => throw new InvalidOperationException("OnGetPatients is not configured.");

    public Func<PatientSummary?> OnGetPatient { get; set; } =
        () => throw new InvalidOperationException("OnGetPatient is not configured.");

    public int? LastPage { get; private set; }

    public int? LastPageSize { get; private set; }

    public int? LastId { get; private set; }

    public string? LastToken { get; private set; }

    public Task<PagedResult<PatientSummary>> GetPatientsAsync(
        int page,
        int pageSize,
        string? token,
        CancellationToken cancellationToken)
    {
        LastPage = page;
        LastPageSize = pageSize;
        LastToken = token;
        return Task.FromResult(OnGetPatients());
    }

    public Task<PatientSummary?> GetPatientAsync(int id, string? token, CancellationToken cancellationToken)
    {
        LastId = id;
        LastToken = token;
        return Task.FromResult(OnGetPatient());
    }
}
