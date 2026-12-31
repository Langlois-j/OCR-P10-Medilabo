using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;

namespace Front.UnitTests.Fakes;

public sealed class FakeAuthenticationService(string? accessToken = null) : IAuthenticationService
{
    public int SignInCount { get; private set; }

    public string? LastSignInScheme { get; private set; }

    public ClaimsPrincipal? LastSignInPrincipal { get; private set; }

    public AuthenticationProperties? LastSignInProperties { get; private set; }

    public Task<AuthenticateResult> AuthenticateAsync(HttpContext context, string? scheme)
    {
        var properties = new AuthenticationProperties();
        if (accessToken is not null)
        {
            properties.StoreTokens([new AuthenticationToken { Name = "access_token", Value = accessToken }]);
        }

        var ticket = new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity("Test")), properties, "Test");
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    public Task ChallengeAsync(HttpContext context, string? scheme, AuthenticationProperties? properties) =>
        throw new NotSupportedException();

    public Task ForbidAsync(HttpContext context, string? scheme, AuthenticationProperties? properties) =>
        throw new NotSupportedException();

    public Task SignInAsync(
        HttpContext context,
        string? scheme,
        ClaimsPrincipal principal,
        AuthenticationProperties? properties)
    {
        SignInCount++;
        LastSignInScheme = scheme;
        LastSignInPrincipal = principal;
        LastSignInProperties = properties;
        return Task.CompletedTask;
    }

    public Task SignOutAsync(HttpContext context, string? scheme, AuthenticationProperties? properties) =>
        throw new NotSupportedException();
}
