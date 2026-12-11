using Api.Controllers;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace ApiTest;

[TestClass]
public class AuthorizationControllerTest
{
    private Mock<ITokenService> _tokenServiceMock = null!;
    private Mock<IUserService> _userServiceMock = null!;
    private AuthorizationController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _tokenServiceMock = new Mock<ITokenService>();
        _userServiceMock = new Mock<IUserService>();
        _controller = new AuthorizationController(
                _tokenServiceMock.Object,
                _userServiceMock.Object);
    }

    [TestMethod]
    public void LoginWithValidUserRequestReturnsOk()
    {
        var email = "email";
        var password = "password";
        var user = new UserForTokenGenerationResponse(
                Guid.NewGuid(),
                "username",
                false,
                false,
                false);
        _userServiceMock.Setup(us =>
                us.GetUserByEmailPassword("email", "password"))
            .Returns(user);

        var result = _controller.Login(new LoginRequest("email", "password"));
        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _tokenServiceMock.Verify(s => s.GenerateToken(user), Times.Once());
        _userServiceMock.Verify(s =>
                s.GetUserByEmailPassword("email", "password"), Times.Once());
    }
}
