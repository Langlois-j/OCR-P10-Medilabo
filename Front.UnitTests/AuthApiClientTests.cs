using System.Net;
using System.Net.Http.Json;
using System.Text;
using Front.Models;
using Front.Services;
using Front.UnitTests.Fakes;

namespace Front.UnitTests;

public class AuthApiClientTests
{
    private static (FakeHttpMessageHandler Handler, FakeHttpClientFactory Factory, AuthApiClient Client) CreateClient(
        Func<HttpRequestMessage, HttpResponseMessage> respond)
    {
        var handler = new FakeHttpMessageHandler(respond);
        var factory = new FakeHttpClientFactory(handler);
        return (handler, factory, new AuthApiClient(factory));
    }

    [Fact]
    public async Task LoginAsyncReturnsTokenWhenCredentialsAreValid()
    {
        var (handler, factory, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new LoginResponse("abc"))
        });

        var token = await client.LoginAsync("Admin", "secret", CancellationToken.None);

        Assert.Equal("abc", token);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/auth/login", handler.LastRequest.RequestUri!.PathAndQuery);
        Assert.Equal("Gateway", factory.LastClientName);
    }

    [Fact]
    public async Task LoginAsyncSendsCredentialsInRequestBody()
    {
        var (handler, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new LoginResponse("abc"))
        });

        await client.LoginAsync("Admin", "secret", CancellationToken.None);

        Assert.Contains("\"username\":\"Admin\"", handler.LastRequestBody);
        Assert.Contains("\"password\":\"secret\"", handler.LastRequestBody);
    }

    [Fact]
    public async Task LoginAsyncReturnsNullWhenCredentialsAreInvalid()
    {
        var (_, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized));

        var token = await client.LoginAsync("Admin", "mauvais", CancellationToken.None);

        Assert.Null(token);
    }

    [Fact]
    public async Task LoginAsyncThrowsWhenServerFails()
    {
        var (_, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));

        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.LoginAsync("Admin", "secret", CancellationToken.None));

        Assert.Equal(HttpStatusCode.InternalServerError, exception.StatusCode);
    }

    [Fact]
    public async Task LoginAsyncThrowsWhenBodyIsNull()
    {
        var (_, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("null", Encoding.UTF8, "application/json")
        });

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.LoginAsync("Admin", "secret", CancellationToken.None));
    }
}
