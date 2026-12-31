using Front.Services;

namespace Front.UnitTests.Fakes;

public sealed class FakeAuthApiClient : IAuthApiClient
{
    public Func<string?> OnLogin { get; set; } =
        () => throw new InvalidOperationException("OnLogin is not configured.");

    public int CallCount { get; private set; }

    public string? LastUsername { get; private set; }

    public string? LastPassword { get; private set; }

    public Task<string?> LoginAsync(string username, string password, CancellationToken cancellationToken)
    {
        CallCount++;
        LastUsername = username;
        LastPassword = password;
        return Task.FromResult(OnLogin());
    }
}
