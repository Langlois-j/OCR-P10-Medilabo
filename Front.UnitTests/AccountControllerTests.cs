using Front.Controllers;
using Front.Models;
using Front.UnitTests.Fakes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;

namespace Front.UnitTests;

public class AccountControllerTests
{
    private static (AccountController Controller, FakeAuthenticationService Auth) CreateController(
        FakeAuthApiClient api)
    {
        var auth = new FakeAuthenticationService();
        var services = new ServiceCollection()
            .AddSingleton<IAuthenticationService>(auth)
            .BuildServiceProvider();
        var httpContext = new DefaultHttpContext { RequestServices = services };

        var controller = new AccountController(api)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider())
        };
        controller.Url = new FakeUrlHelper(controller.ControllerContext);

        return (controller, auth);
    }

    [Fact]
    public void LoginGetReturnsViewWithEmptyModelAndHidesNavigation()
    {
        var (controller, _) = CreateController(new FakeAuthApiClient());

        var result = controller.Login();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<LoginViewModel>(view.Model);
        Assert.Equal(string.Empty, model.Username);
        Assert.Equal(string.Empty, model.Password);
        Assert.True(view.ViewData["HideNavigation"] is true);
    }

    [Fact]
    public async Task LoginPostReturnsViewWithoutCallingApiWhenModelIsInvalid()
    {
        var api = new FakeAuthApiClient();
        var (controller, auth) = CreateController(api);
        controller.ModelState.AddModelError("Username", "required");
        var model = new LoginViewModel();

        var result = await controller.Login(model, CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(model, view.Model);
        Assert.Equal(0, api.CallCount);
        Assert.Equal(0, auth.SignInCount);
        Assert.True(view.ViewData["HideNavigation"] is true);
    }

    [Fact]
    public async Task LoginPostAddsModelErrorWhenCredentialsAreInvalid()
    {
        var api = new FakeAuthApiClient { OnLogin = () => null };
        var (controller, auth) = CreateController(api);
        var model = new LoginViewModel { Username = "Admin", Password = "mauvais" };

        var result = await controller.Login(model, CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(model, view.Model);
        Assert.False(controller.ModelState.IsValid);
        Assert.Single(controller.ModelState[string.Empty]!.Errors);
        Assert.Equal(0, auth.SignInCount);
        Assert.True(view.ViewData["HideNavigation"] is true);
    }

    [Fact]
    public async Task LoginPostSignsInWithCookieSchemeAndStoresToken()
    {
        var api = new FakeAuthApiClient { OnLogin = () => "abc" };
        var (controller, auth) = CreateController(api);
        var model = new LoginViewModel { Username = "Admin", Password = "secret" };

        await controller.Login(model, CancellationToken.None);

        Assert.Equal("Admin", api.LastUsername);
        Assert.Equal("secret", api.LastPassword);
        Assert.Equal(1, auth.SignInCount);
        Assert.Equal(CookieAuthenticationDefaults.AuthenticationScheme, auth.LastSignInScheme);
        Assert.Equal("Admin", auth.LastSignInPrincipal!.Identity!.Name);
        Assert.Equal("abc", auth.LastSignInProperties!.GetTokenValue("access_token"));
    }

    [Fact]
    public async Task LoginPostRedirectsToPatientsIndexWhenCredentialsAreValid()
    {
        var api = new FakeAuthApiClient { OnLogin = () => "abc" };
        var (controller, _) = CreateController(api);
        var model = new LoginViewModel { Username = "Admin", Password = "secret" };

        var result = await controller.Login(model, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Patients", redirect.ControllerName);
    }

    [Fact]
    public void LoginPostRequiresAntiForgeryToken()
    {
        var method = typeof(AccountController).GetMethod(
            nameof(AccountController.Login),
            [typeof(LoginViewModel), typeof(CancellationToken)]);

        Assert.NotNull(method);
        Assert.NotNull(Attribute.GetCustomAttribute(method, typeof(ValidateAntiForgeryTokenAttribute)));
    }
}
