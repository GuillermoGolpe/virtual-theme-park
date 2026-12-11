using System.Security.Claims;

using Api.Controllers;
using DTO.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace ApiTest;

[TestClass]
public class UserControllerTest
{
    private Mock<IUserService> _service = null!;
    private UserController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _service = new Mock<IUserService>();
        _controller = new UserController(_service.Object);
    }

    [TestMethod]
    public void SignUp_ReturnsCreated()
    {
        var request = new CreateVisitorRequest("name", "lastname", "mail@gmail.com", "password", DateTime.Now);
        var result = _controller.SignUp(request);

        Assert.IsInstanceOfType<ObjectResult>(result);
        var objectResult = result as ObjectResult;
        Assert.AreEqual(StatusCodes.Status201Created, objectResult!.StatusCode);
        _service.Verify(s => s.CreateVisitor(request, out It.Ref<bool>.IsAny), Times.Once());
    }

    [TestMethod]
    public void CreateUser_ReturnsCreated()
    {
        var request = new AdminCreateUserRequest("name", "lastname", "mail@gmail.com",
            "password", null, null, true, DateTime.Now, null);
        var result = _controller.CreateUser(request);

        Assert.IsInstanceOfType<CreatedAtActionResult>(result);
        var objectResult = result as CreatedAtActionResult;
        Assert.AreEqual(StatusCodes.Status201Created, objectResult!.StatusCode);
        _service.Verify(s => s.CreateUserAsAdmin(request), Times.Once());
    }

    [TestMethod]
    public void ModifyVisitor_Returns200OnValidUser()
    {
        var userId = Guid.NewGuid();

        var userClaims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };
        var identity = new ClaimsIdentity(userClaims);
        var claimsPrincipal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };

        var request = new ModifyUserRequest(
                "name",
                "lastName",
                "password2",
                DateTime.Today);
        _service.Setup(s => s.Modify(userId, request));

        var result = _controller.UserModifiesThemselves(request);
        _service.Verify(s => s.Modify(userId, request), Times.Once());

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        var objectResult = result.Result as OkObjectResult;
        Assert.AreEqual(StatusCodes.Status200OK, objectResult!.StatusCode);
    }

    [TestMethod]
    public void GetUserById_ReturnsOk()
    {
        var userId = Guid.NewGuid();

        var result = _controller.GetUserById(userId);

        _service.Verify(s => s.GetUserResponseById(userId), Times.Once());

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        var objectResult = result.Result as OkObjectResult;
        Assert.AreEqual(StatusCodes.Status200OK, objectResult!.StatusCode);
    }

    [TestMethod]
    public void GetUserCurrentUser_ReturnsOk()
    {
        var userId = Guid.NewGuid();

        var userClaims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };
        var identity = new ClaimsIdentity(userClaims);
        var claimsPrincipal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };

        var result = _controller.GetCurrentUser();

        _service.Verify(s => s.GetUserPersonalProfileResponseById(userId), Times.Once());

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        var objectResult = result.Result as OkObjectResult;
        Assert.AreEqual(StatusCodes.Status200OK, objectResult!.StatusCode);
    }

    [TestMethod]
    public void GetAllUsers_ReturnsOk()
    {
        var result = _controller.GetUsers();

        _service.Verify(s => s.GetUsersResponse(), Times.Once());

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        var objectResult = result.Result as OkObjectResult;
        Assert.AreEqual(StatusCodes.Status200OK, objectResult!.StatusCode);
    }
}
