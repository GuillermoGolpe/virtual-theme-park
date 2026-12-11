using System.Net;
using System.Security.Claims;

using Api.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;

namespace ApiTest;

[TestClass]
public class AuthorizationFilterAttributeTest
{
    private Mock<HttpContext> _httpContextMock = null!;
    private AuthorizationFilterContext _context = null!;
    private AuthorizationFilterAttribute _attribute = null!;

    [TestInitialize]
    public void Startup()
    {
        _httpContextMock = new Mock<HttpContext>(MockBehavior.Strict);

        _context = new AuthorizationFilterContext(
                new ActionContext(
                    _httpContextMock.Object,
                    new RouteData(),
                    new ActionDescriptor()),
                []);
    }

    [TestMethod]
    public void OnAuthorizationChangesFilterContextResultToForbiddenWhenUserIsNotAuthorized()
    {
        var userPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.Role, "Operator"),
                    new Claim(ClaimTypes.Role, "Admin"),
                ]));
        _httpContextMock.Setup(c => c.User).Returns(userPrincipal);
        _attribute = new AuthorizationFilterAttribute("Visitor");

        _attribute.OnAuthorization(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.Forbidden, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.Forbidden).ToString(),
                GetStatusCode(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnAuthorizationDoesNotChangeContextResultWhenUserIsAuthorized()
    {
        var userPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.Role, "Visitor"),
                ]));
        _httpContextMock.Setup(c => c.User).Returns(userPrincipal);
        _attribute = new AuthorizationFilterAttribute("Visitor");

        _attribute.OnAuthorization(_context);

        var response = _context.Result;
        Assert.IsNotInstanceOfType<ObjectResult>(response);
    }

    private string GetStatusCode(object value) =>
        value
            .GetType()
            .GetProperty("StatusCode")!
            .GetValue(value)!
            .ToString()!;
}
