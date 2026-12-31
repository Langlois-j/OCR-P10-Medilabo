using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Front.UnitTests.Fakes;

public sealed class FakeUrlHelper(ActionContext context) : IUrlHelper
{
    public ActionContext ActionContext { get; } = context;

    public string? Action(UrlActionContext actionContext) => "/";

    public string? Content(string? contentPath) => contentPath;

    public bool IsLocalUrl(string? url) => true;

    public string? RouteUrl(UrlRouteContext routeContext) => "/";

    public string? Link(string? routeName, object? values) => "/";
}
