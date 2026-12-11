using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Api.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.IdentityModel.Tokens;
using Moq;

namespace ApiTest;

[TestClass]
public class AuthenticationFilterTest
{
    private Mock<HttpContext> _httpContextMock = null!;
    private AuthorizationFilterContext _context = null!;
    private readonly string _testKey = "TESTING_KEY_WHICH_IS_VERY_LONG_AND_COMPLEX";
    private readonly string _testIssuer = "TestIssuer";
    private readonly string _testAudience = "TestAudience";
    private AuthenticationFilter _authFilter = null!;

    [TestInitialize]
    public void Startup()
    {
        _httpContextMock = new Mock<HttpContext>();

        var validationParams = new TokenValidationParameters
        {
            IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_testKey)),
            ValidIssuer = _testIssuer,
            ValidAudience = _testAudience,
            ClockSkew = TimeSpan.Zero,
        };

        _authFilter = new(validationParams);

        _context = new AuthorizationFilterContext(
                new ActionContext(
                    _httpContextMock.Object,
                    new RouteData(),
                    new ActionDescriptor()),
                []);
    }

    [TestMethod]
    public void OnAuthorizationUpdatesContextUserClaims()
    {
        List<Claim> userClaims = [
            new Claim(ClaimTypes.Name, "Name"),
            new Claim(ClaimTypes.Role, "Admin"),
        ];

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_testKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
                _testIssuer,
                _testAudience,
                userClaims,
                expires: DateTime.Now.AddMonths(3),
                signingCredentials: credentials);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.WriteToken(token);

        var headerDictionary = new HeaderDictionary
        {
            { "Authorization", $"Bearer {jwt}" },
        };
        _httpContextMock.Setup(c => c.Request.Headers).Returns(headerDictionary);

        var user = new ClaimsPrincipal();
        _httpContextMock.Setup(c => c.User).Returns(user);

        _authFilter.OnAuthorization(_context);

        Assert.IsTrue(user.Claims.Any(c =>
                    c.Type == ClaimTypes.Name
                    && c.Value == "Name"));
        Assert.IsTrue(user.Claims.Any(c =>
                    c.Type == ClaimTypes.Role
                    && c.Value == "Admin"));
    }

    [TestMethod]
    public void OnAuthorizationWithNoAuthorizationTokenProvidesUnauthroizedResult()
    {
        var headerDictionary = new HeaderDictionary();
        _httpContextMock.Setup(c => c.Request.Headers).Returns(headerDictionary);

        var user = new ClaimsPrincipal();
        _httpContextMock.Setup(c => c.User).Returns(user);

        _authFilter.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(UnauthorizedResult));
    }

    [TestMethod]
    public void OnAuthorizationWithMalformedTokenProvidesUnauthorizedResult()
    {
        List<Claim> userClaims = [
            new Claim(ClaimTypes.Name, "Name"),
            new Claim(ClaimTypes.Role, "Admin"),
        ];

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_testKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
                _testIssuer,
                _testAudience,
                userClaims,
                expires: DateTime.Now.AddMonths(3),
                signingCredentials: credentials);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.WriteToken(token);

        var headerDictionary = new HeaderDictionary
        {
            { "Authorization", "Bearer some_malformed_token" },
        };
        _httpContextMock.Setup(c => c.Request.Headers).Returns(headerDictionary);

        var user = new ClaimsPrincipal();
        _httpContextMock.Setup(c => c.User).Returns(user);

        _authFilter.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(UnauthorizedResult));
    }

    [TestMethod]
    public void OnAuthorizationWithNoBearerStartingTokenProvidesUnauthorizedResult()
    {
        List<Claim> userClaims = [
            new Claim(ClaimTypes.Name, "Name"),
            new Claim(ClaimTypes.Role, "Admin"),
        ];

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_testKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
                _testIssuer,
                _testAudience,
                userClaims,
                expires: DateTime.Now.AddMonths(3),
                signingCredentials: credentials);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.WriteToken(token);

        var headerDictionary = new HeaderDictionary
        {
            { "Authorization", jwt },
        };
        _httpContextMock.Setup(c => c.Request.Headers).Returns(headerDictionary);

        var user = new ClaimsPrincipal();
        _httpContextMock.Setup(c => c.User).Returns(user);

        _authFilter.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(UnauthorizedResult));
    }

    [TestMethod]
    public void OnAuthorizationWithInvalidIssuerProvidesUnauthorizedResult()
    {
        List<Claim> userClaims = [
            new Claim(ClaimTypes.Name, "Name"),
            new Claim(ClaimTypes.Role, "Admin"),
        ];

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_testKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
                "InvalidIssuer",
                _testAudience,
                userClaims,
                expires: DateTime.Now.AddMonths(3),
                signingCredentials: credentials);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.WriteToken(token);

        var headerDictionary = new HeaderDictionary
        {
            { "Authorization", $"Bearer {jwt}" },
        };
        _httpContextMock.Setup(c => c.Request.Headers).Returns(headerDictionary);

        var user = new ClaimsPrincipal();
        _httpContextMock.Setup(c => c.User).Returns(user);

        _authFilter.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(UnauthorizedResult));
    }

    [TestMethod]
    public void OnAuthorizationWithInvalidAudienceProvidesUnauthorizedResult()
    {
        List<Claim> userClaims = [
            new Claim(ClaimTypes.Name, "Name"),
            new Claim(ClaimTypes.Role, "Admin"),
        ];

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_testKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
                _testIssuer,
                "InvalidAudience",
                userClaims,
                expires: DateTime.Now.AddMonths(3),
                signingCredentials: credentials);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.WriteToken(token);

        var headerDictionary = new HeaderDictionary
        {
            { "Authorization", $"Bearer {jwt}" },
        };
        _httpContextMock.Setup(c => c.Request.Headers).Returns(headerDictionary);

        var user = new ClaimsPrincipal();
        _httpContextMock.Setup(c => c.User).Returns(user);

        _authFilter.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(UnauthorizedResult));
    }

    [TestMethod]
    public void OnAuthorizationWithExpiredTokenProvidesUnauthorizedResult()
    {
        List<Claim> userClaims = [
            new Claim(ClaimTypes.Name, "Name"),
            new Claim(ClaimTypes.Role, "Admin"),
        ];

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_testKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
                _testIssuer,
                _testAudience,
                userClaims,
                expires: DateTime.Now.AddMonths(-3),
                signingCredentials: credentials);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.WriteToken(token);

        var headerDictionary = new HeaderDictionary
        {
            { "Authorization", $"Bearer {jwt}" },
        };
        _httpContextMock.Setup(c => c.Request.Headers).Returns(headerDictionary);

        var user = new ClaimsPrincipal();
        _httpContextMock.Setup(c => c.User).Returns(user);

        _authFilter.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(UnauthorizedResult));
    }

    [TestMethod]
    public void OnAuthorizationWithInvalidCredentialsProvidesUnauthorizedResult()
    {
        List<Claim> userClaims = [
            new Claim(ClaimTypes.Name, "Name"),
            new Claim(ClaimTypes.Role, "Admin"),
        ];

        var invalidKey = "TESTING_KEY_WHICH_IS_VERY_LONG_AND_COMPLEX_AND_WRONG";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(invalidKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
                _testIssuer,
                _testAudience,
                userClaims,
                expires: DateTime.Now.AddMonths(-3),
                signingCredentials: credentials);
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.WriteToken(token);

        var headerDictionary = new HeaderDictionary
        {
            { "Authorization", $"Bearer {jwt}" },
        };
        _httpContextMock.Setup(c => c.Request.Headers).Returns(headerDictionary);

        var user = new ClaimsPrincipal();
        _httpContextMock.Setup(c => c.User).Returns(user);

        _authFilter.OnAuthorization(_context);

        Assert.IsInstanceOfType(_context.Result, typeof(UnauthorizedResult));
    }
}
