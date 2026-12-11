using System.Net;
using System.Security.Claims;
using Api.Filters;
using Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;

namespace ApiTest;

[TestClass]
public class ExceptionFilterTest
{
    private ExceptionContext _context = null!;
    private ExceptionFilter _filter = null!;

    [TestInitialize]
    public void Initialize()
    {
        _context = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            []);
        _filter = new ExceptionFilter();
    }

    [TestMethod]
    public void OnException_WhenAttractionNotFoundException_ShouldReturnNotFound()
    {
        _context.Exception = new AttractionNotFoundException("Message");
        _filter.OnException(_context);

        Assert.IsNotNull(_context.Result);
        Assert.IsInstanceOfType<ObjectResult>(_context.Result);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.NotFound, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.NotFound).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenIncidentNotFoundException_ShouldReturnNotFound()
    {
        _context.Exception = new IncidentNotFoundException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.NotFound, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.NotFound).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenSpecialEventNotFoundException_ShouldReturnNotFound()
    {
        _context.Exception = new SpecialEventNotFoundException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.NotFound, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.NotFound).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenTicketNotFoundException_ShouldReturnNotFound()
    {
        _context.Exception = new TicketNotFoundException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.NotFound, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.NotFound).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenUserNotFoundException_ShouldReturnNotFound()
    {
        _context.Exception = new UserNotFoundException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.NotFound, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.NotFound).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenRewardNotFoundException_ShouldReturnNotFound()
    {
        _context.Exception = new RewardNotFoundException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.NotFound, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.NotFound).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenAttractionUnavailableException_ShouldReturnConflict()
    {
        _context.Exception = new AttractionUnavailableException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.Conflict, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.Conflict).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenCapacityFullException_ShouldReturnConflict()
    {
        _context.Exception = new CapacityFullException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.Conflict, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.Conflict).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenInvalidAttractionConditionsException_ShouldReturnBadRequest()
    {
        _context.Exception = new InvalidAttractionConditionsException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.BadRequest).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenDuplicateUserException_ShouldReturnConflict()
    {
        _context.Exception = new DuplicateUserException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;
        Assert.AreEqual((int)HttpStatusCode.Conflict, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.Conflict).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenDuplicateIncidentException_ShouldReturnConflict()
    {
        _context.Exception = new DuplicateIncidentException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;
        Assert.AreEqual((int)HttpStatusCode.Conflict, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.Conflict).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenInvalidRankingStrategyException_ShouldReturnBadRequest()
    {
        _context.Exception = new InvalidRankingStrategyException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.BadRequest).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenInvalidRoleException_ShouldReturnBadRequest()
    {
        _context.Exception = new InvalidRoleException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.BadRequest).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenInvalidTicketException_ShouldReturnBadRequest()
    {
        _context.Exception = new InvalidTicketException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.BadRequest).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenInvalidTimeConfigurationException_ShouldReturnConflict()
    {
        _context.Exception = new InvalidTimeConfigurationException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.Conflict, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.Conflict).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenInvalidTokenConfigException_ShouldReturnBadRequest()
    {
        _context.Exception = new InvalidTokenConfigException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.BadRequest).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenInvalidVisitorConditionsException_ShouldReturnBadRequest()
    {
        _context.Exception = new InvalidVisitorConditionsException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.BadRequest).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenInvalidRewardConditionsException_ShouldReturnBadRequest()
    {
        _context.Exception = new InvalidRewardConditionsException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.BadRequest).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenNullBirthDateException_ShouldReturnBadRequest()
    {
        _context.Exception = new NullBirthDateException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.BadRequest).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenNullIncidentException_ShouldReturnBadRequest()
    {
        _context.Exception = new NullIncidentException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.BadRequest).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenUnauthorizedException_ShouldReturnUnauthorized()
    {
        _context.Exception = new UnauthorizedException("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.Unauthorized, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.Unauthorized).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenGenericException_ShouldReturnInternalServerError()
    {
        _context.Exception = new Exception("Message");
        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.InternalServerError, concreteResponse!.StatusCode);
        Assert.AreEqual(
                ((int)HttpStatusCode.InternalServerError).ToString(),
                GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenInvalidDateRangeException_ShouldReturnBadRequest()
    {
        _context.Exception = new InvalidDateRangeException("Message");

        _filter.OnException(_context);

        var response = _context.Result;
        var concreteResponse = response as ObjectResult;

        Assert.AreEqual((int)HttpStatusCode.BadRequest, concreteResponse!.StatusCode);
        Assert.AreEqual(
            ((int)HttpStatusCode.BadRequest).ToString(),
            GetStatusCode(concreteResponse.Value!));
        Assert.AreEqual("Message", GetMessage(concreteResponse.Value!));
    }

    [TestMethod]
    public void OnException_WhenUserIsAuthenticatedWithValidId_ShouldProcessException()
    {
        var userId = Guid.NewGuid();
        var userClaims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };
        var identity = new ClaimsIdentity(userClaims, "TestAuth");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        var httpContextMock = new Mock<HttpContext>();
        httpContextMock.Setup(c => c.User).Returns(claimsPrincipal);

        var contextWithUser = new ExceptionContext(
            new ActionContext(
                httpContextMock.Object,
                new RouteData(),
                new ActionDescriptor()),
            []);

        contextWithUser.Exception = new Exception("Generic error with user");

        _filter.OnException(contextWithUser);

        var response = contextWithUser.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, response.StatusCode);
    }

    private string GetStatusCode(object value) =>
        value
            .GetType()
            .GetProperty("StatusCode")!
            .GetValue(value)!
            .ToString()!;

    private string GetMessage(object value) =>
        value
            .GetType()
            .GetProperty("Message")!
            .GetValue(value)!
            .ToString()!;
}
