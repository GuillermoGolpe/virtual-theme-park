using System.Security.Claims;

using Api.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace ApiTest;

[TestClass]
public class PointRecordControllerTest
{
    private Mock<IUserService> _userService = null!;
    private Mock<ISystemConfigurationService> _configService = null!;
    private PointRecordController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _userService = new Mock<IUserService>();
        _configService = new Mock<ISystemConfigurationService>();
        _controller = new PointRecordController(
                _userService.Object, _configService.Object);
    }

    [TestMethod]
    public void GetUserPointRecords_CallsUserPointRecords()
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

        var today = DateTime.Today;
        _configService.Setup(s => s.GetActiveStrategy()).Returns("strategy");
        _configService.Setup(s => s.GetConfigurationTime()).Returns(today);
        _userService.Setup(s => s.GetUserPointRecords(userId, today, "strategy"));

        var result = _controller.GetUserPointRecords();
        _userService.Verify(s => s.GetUserPointRecords(userId, today, "strategy"), Times.Once());
    }
}
