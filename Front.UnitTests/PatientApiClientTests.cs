using System.Net;
using System.Net.Http.Json;
using System.Text;
using Front.Models;
using Front.Services;
using Front.UnitTests.Fakes;

namespace Front.UnitTests;

public class PatientApiClientTests
{
    private static PatientSummary SamplePatient() =>
        new(3, "Test", "TestInDanger", new DateOnly(2004, 6, 18), "M", "3 Club Road", "300-444-5555");

    private static (FakeHttpMessageHandler Handler, FakeHttpClientFactory Factory, PatientApiClient Client) CreateClient(
        Func<HttpRequestMessage, HttpResponseMessage> respond)
    {
        var handler = new FakeHttpMessageHandler(respond);
        var factory = new FakeHttpClientFactory(handler);
        return (handler, factory, new PatientApiClient(factory));
    }

    [Fact]
    public async Task GetPatientsAsyncWhenResponseIsOkReturnsPagedPatients()
    {
        var expected = new PagedResult<PatientSummary>(
            [new PatientSummary(1, "Test", "TestNone", new DateOnly(1966, 12, 31), "F", "1 Brookside St", "100-222-3333")],
            2,
            10,
            25);
        var (handler, factory, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(expected)
        });

        var result = await client.GetPatientsAsync(2, 10, "jeton", CancellationToken.None);

        Assert.Equal("/patients?page=2&pageSize=10", handler.LastRequest!.RequestUri!.PathAndQuery);
        Assert.Equal("Gateway", factory.LastClientName);
        Assert.Equal(2, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(25, result.TotalCount);
        Assert.Equal("TestNone", result.Items[0].LastName);
    }

    [Fact]
    public async Task GetPatientsAsyncSendsBearerTokenWhenTokenIsProvided()
    {
        var empty = new PagedResult<PatientSummary>([], 1, 10, 0);
        var (handler, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(empty)
        });

        await client.GetPatientsAsync(1, 10, "jeton", CancellationToken.None);

        var authorization = handler.LastRequest!.Headers.Authorization;
        Assert.NotNull(authorization);
        Assert.Equal("Bearer", authorization.Scheme);
        Assert.Equal("jeton", authorization.Parameter);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task GetPatientsAsyncSendsNoAuthorizationHeaderWhenTokenIsMissing(string? token)
    {
        var empty = new PagedResult<PatientSummary>([], 1, 10, 0);
        var (handler, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(empty)
        });

        await client.GetPatientsAsync(1, 10, token, CancellationToken.None);

        Assert.Null(handler.LastRequest!.Headers.Authorization);
    }

    [Fact]
    public async Task GetPatientsAsyncThrowsWhenResponseIsUnauthorized()
    {
        var (_, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized));

        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.GetPatientsAsync(1, 10, "jeton", CancellationToken.None));

        Assert.Equal(HttpStatusCode.Unauthorized, exception.StatusCode);
    }

    [Fact]
    public async Task GetPatientsAsyncThrowsWhenBodyIsNull()
    {
        var (_, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("null", Encoding.UTF8, "application/json")
        });

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.GetPatientsAsync(1, 10, "jeton", CancellationToken.None));
    }

    [Fact]
    public async Task GetPatientAsyncReturnsPatientWhenResponseIsOk()
    {
        var expected = SamplePatient();
        var (handler, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(expected)
        });

        var result = await client.GetPatientAsync(3, "jeton", CancellationToken.None);

        Assert.Equal("/patients/3", handler.LastRequest!.RequestUri!.PathAndQuery);
        Assert.NotNull(result);
        Assert.Equal(3, result.Id);
        Assert.Equal("TestInDanger", result.LastName);
        Assert.Equal(new DateOnly(2004, 6, 18), result.BirthDate);
    }

    [Fact]
    public async Task GetPatientAsyncReturnsNullWhenPatientIsNotFound()
    {
        var (_, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.NotFound));

        var result = await client.GetPatientAsync(999, "jeton", CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetPatientAsyncThrowsWhenResponseIsUnauthorized()
    {
        var (_, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized));

        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.GetPatientAsync(3, "jeton", CancellationToken.None));

        Assert.Equal(HttpStatusCode.Unauthorized, exception.StatusCode);
    }

    [Fact]
    public async Task GetPatientAsyncThrowsWhenBodyIsNull()
    {
        var (_, _, client) = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("null", Encoding.UTF8, "application/json")
        });

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.GetPatientAsync(3, "jeton", CancellationToken.None));
    }
}
