using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using DTO.Response;
using Exceptions;
using Microsoft.Extensions.Configuration;
using Services;

namespace ServicesTest;

[TestClass]
public class TokenServiceTest
{
    private TokenService? _tokenService;

    [TestInitialize]
    public void Setup()
    {
        var builder = new ConfigurationBuilder();

        var configDictionary = new Dictionary<string, string>
        {
           { "Jwt:Key", "TESTING_KEY_WHICH_IS_VERY_LONG_AND_COMPLEX" },
           { "Jwt:Issuer", "TestIssuer" },
           { "Jwt:Audience", "TestAudience" },
        };

        builder.AddInMemoryCollection(configDictionary!);
        _tokenService = new TokenService(builder.Build());
    }

    [TestMethod]
    public void GenerateTokenForNoRoleUserTest()
    {
        var user = new UserForTokenGenerationResponse(
                Guid.NewGuid(),
                "email",
                false,
                false,
                false);
        var tokenString = _tokenService!.GenerateToken(user!);

        var handler = new JwtSecurityTokenHandler();
        var decodedToken = handler.ReadJwtToken(tokenString);

        Assert.AreEqual(user.Id.ToString(),
                decodedToken.Claims.FirstOrDefault(c =>
                    c.Type == JwtRegisteredClaimNames.Sub)?.Value);
        Assert.AreEqual(user.Email!,
                decodedToken.Claims.FirstOrDefault(c =>
                    c.Type == JwtRegisteredClaimNames.Email)?.Value);

        Assert.IsFalse(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Visitor"));
        Assert.IsFalse(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Operator"));
        Assert.IsFalse(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Admin"));
    }

    [TestMethod]
    public void GenerateTokenForNoKey_ThrowsException()
    {
        var builder = new ConfigurationBuilder();

        var configDictionary = new Dictionary<string, string>
        {
           { "Jwt:Issuer", "TestIssuer" },
           { "Jwt:Audience", "TestAudience" },
        };

        builder.AddInMemoryCollection(configDictionary!);
        _tokenService = new TokenService(builder.Build());

        var user = new UserForTokenGenerationResponse(
                Guid.NewGuid(),
                "email",
                false,
                false,
                false);
        Assert.ThrowsException<InvalidTokenConfigException>(() =>
                _tokenService!.GenerateToken(user!));
    }

    [TestMethod]
    public void GenerateTokenForVisitorTest()
    {
        var user = new UserForTokenGenerationResponse(
                Guid.NewGuid(),
                "email",
                true,
                false,
                false);
        var tokenString = _tokenService!.GenerateToken(user!);

        var handler = new JwtSecurityTokenHandler();
        var decodedToken = handler.ReadJwtToken(tokenString);

        Assert.AreEqual(user.Id.ToString(),
                decodedToken.Claims.FirstOrDefault(c =>
                    c.Type == JwtRegisteredClaimNames.Sub)?.Value);
        Assert.AreEqual(user.Email!,
                decodedToken.Claims.FirstOrDefault(c =>
                    c.Type == JwtRegisteredClaimNames.Email)?.Value);

        Assert.IsTrue(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Visitor"));
        Assert.IsFalse(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Operator"));
        Assert.IsFalse(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Admin"));
    }

    [TestMethod]
    public void GenerateTokenForOperatorTest()
    {
        var user = new UserForTokenGenerationResponse(
                Guid.NewGuid(),
                "email",
                false,
                true,
                false);
        var tokenString = _tokenService!.GenerateToken(user!);

        var handler = new JwtSecurityTokenHandler();
        var decodedToken = handler.ReadJwtToken(tokenString);

        Assert.AreEqual(user.Id.ToString(),
                decodedToken.Claims.FirstOrDefault(c =>
                    c.Type == JwtRegisteredClaimNames.Sub)?.Value);
        Assert.AreEqual(user.Email!,
                decodedToken.Claims.FirstOrDefault(c =>
                    c.Type == JwtRegisteredClaimNames.Email)?.Value);

        Assert.IsFalse(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Visitor"));
        Assert.IsTrue(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Operator"));
        Assert.IsFalse(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Admin"));
    }

    [TestMethod]
    public void GenerateTokenForAdminTest()
    {
        var user = new UserForTokenGenerationResponse(
                Guid.NewGuid(),
                "email",
                false,
                false,
                true);
        var tokenString = _tokenService!.GenerateToken(user!);

        var handler = new JwtSecurityTokenHandler();
        var decodedToken = handler.ReadJwtToken(tokenString);

        Assert.AreEqual(user.Id.ToString(),
                decodedToken.Claims.FirstOrDefault(c =>
                    c.Type == JwtRegisteredClaimNames.Sub)?.Value);
        Assert.AreEqual(user.Email!,
                decodedToken.Claims.FirstOrDefault(c =>
                    c.Type == JwtRegisteredClaimNames.Email)?.Value);

        Assert.IsFalse(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Visitor"));
        Assert.IsFalse(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Operator"));
        Assert.IsTrue(decodedToken.Claims.Any(c =>
                    c.Type == ClaimTypes.Role && c.Value == "Admin"));
    }
}
