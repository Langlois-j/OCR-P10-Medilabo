using System.Net;
using Front.Models;

namespace Front.Services;

public sealed class AuthApiClient(IHttpClientFactory httpClientFactory) : IAuthApiClient
{
    public async Task<string?> LoginAsync(string username, string password, CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient("Gateway");

        using var response = await client.PostAsJsonAsync(
            "auth/login",
            new { Username = username, Password = password },
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken);
        return result?.Token ?? throw new InvalidOperationException("La réponse du serveur est vide.");
    }
}
