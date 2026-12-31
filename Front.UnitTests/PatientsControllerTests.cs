using System.Net;
using Front.Controllers;
using Front.Models;
using Front.UnitTests.Fakes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;


namespace Front.UnitTests;

public class PatientsControllerTests
{
    private static readonly PatientSummary _samplePatient =
        new(3, "Test", "TestInDanger", new DateOnly(2004, 6, 18), "M", "3 Club Road", "300-444-5555");

    private static readonly PagedResult<PatientSummary> _samplePage = new([_samplePatient], 2, 10, 25);

    private static PatientsController CreateController(FakePatientApiClient api, string? token = "jeton")
    {
        var services = new ServiceCollection()
            .AddSingleton<IAuthenticationService>(new FakeAuthenticationService(token))
            .BuildServiceProvider();
        var httpContext = new DefaultHttpContext { RequestServices = services };

        return new PatientsController(api)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider())
        };
    }

    private static HttpRequestException ApiError(HttpStatusCode statusCode) =>
        new("API error", null, statusCode);

    [Fact]
    public async Task IndexReturnsViewWithPatientsAndForwardsToken()
    {
        var api = new FakePatientApiClient { OnGetPatients = () => _samplePage };
        var controller = CreateController(api);

        var result = await controller.Index(2, CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(_samplePage, view.Model);
        Assert.Equal(2, api.LastPage);
        Assert.Equal(10, api.LastPageSize);
        Assert.Equal("jeton", api.LastToken);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public async Task IndexUsesFirstPageWhenPageIsBelowOne(int page)
    {
        var api = new FakePatientApiClient { OnGetPatients = () => _samplePage };
        var controller = CreateController(api);

        await controller.Index(page, CancellationToken.None);

        Assert.Equal(1, api.LastPage);
    }

    [Fact]
    public async Task IndexForwardsNullTokenWhenNoTokenIsStored()
    {
        var api = new FakePatientApiClient { OnGetPatients = () => _samplePage };
        var controller = CreateController(api, token: null);

        await controller.Index(1, CancellationToken.None);

        Assert.Null(api.LastToken);
    }

    [Fact]
    public async Task IndexReturnsAuthenticationRequiredPageWhenApiIsUnauthorized()
    {
        var api = new FakePatientApiClient { OnGetPatients = () => throw ApiError(HttpStatusCode.Unauthorized) };
        var controller = CreateController(api);

        var result = await controller.Index(1, CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("StatusMessage", view.ViewName);
        Assert.Equal(StatusCodes.Status401Unauthorized, controller.Response.StatusCode);
        Assert.True(view.ViewData["HideNavigation"] is true);
    }

    [Fact]
    public async Task IndexRethrowsOtherApiErrors()
    {
        var api = new FakePatientApiClient { OnGetPatients = () => throw ApiError(HttpStatusCode.InternalServerError) };
        var controller = CreateController(api);

        await Assert.ThrowsAsync<HttpRequestException>(() => controller.Index(1, CancellationToken.None));
    }

    [Fact]
    public async Task DetailsReturnsViewWithPatientAndForwardsToken()
    {
        var api = new FakePatientApiClient { OnGetPatient = () => _samplePatient };
        var controller = CreateController(api);

        var result = await controller.Details(3, CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(_samplePatient, view.Model);
        Assert.Equal(3, api.LastId);
        Assert.Equal("jeton", api.LastToken);
    }

    [Fact]
    public async Task DetailsReturnsNotFoundPageWhenPatientDoesNotExist()
    {
        var api = new FakePatientApiClient { OnGetPatient = () => null };
        var controller = CreateController(api);

        var result = await controller.Details(999, CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("StatusMessage", view.ViewName);
        Assert.Equal(StatusCodes.Status404NotFound, controller.Response.StatusCode);
        Assert.Null(view.ViewData["HideNavigation"]);
    }

    [Fact]
    public async Task DetailsReturnsAuthenticationRequiredPageWhenApiIsUnauthorized()
    {
        var api = new FakePatientApiClient { OnGetPatient = () => throw ApiError(HttpStatusCode.Unauthorized) };
        var controller = CreateController(api);

        var result = await controller.Details(3, CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("StatusMessage", view.ViewName);
        Assert.Equal(StatusCodes.Status401Unauthorized, controller.Response.StatusCode);
        Assert.True(view.ViewData["HideNavigation"] is true);
    }

    [Fact]
    public void ControllerRequiresAuthorization()
    {
        var attribute = Attribute.GetCustomAttribute(typeof(PatientsController), typeof(AuthorizeAttribute));

        Assert.NotNull(attribute);
    }
}
