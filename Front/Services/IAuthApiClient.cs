namespace Front.Services;

public interface IAuthApiClient
{
    Task<string?> LoginAsync(string username, string password, CancellationToken cancellationToken);
}
