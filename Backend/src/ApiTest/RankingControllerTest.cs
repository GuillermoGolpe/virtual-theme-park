using Api.Controllers;
using DTO.Request;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace ApiTest;

[TestClass]
public class RankingControllerTest
{
    private Mock<ISystemConfigurationService> _configService = null!;
    private Mock<IUserService> _userService = null!;
    private RankingController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _configService = new Mock<ISystemConfigurationService>();
        _userService = new Mock<IUserService>();
        _controller = new RankingController(_configService.Object, _userService.Object);
    }

    [TestMethod]
    public void GetActualStrategy_ReturnsOk()
    {
        var result = _controller.GetStrategies(true);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _configService.Verify(s => s.GetAllStrategiesOrActive(true), Times.Once());
    }

    [TestMethod]
    public void SetActiveStrategy_ReturnsOk()
    {
        var newStrategy = "ByCombo";
        var now = DateTime.Now;
        _configService.Setup(s => s.GetActiveStrategy()).Returns("ByAttractionType");
        _configService.Setup(s => s.GetConfigurationTime()).Returns(now);

        var result = _controller.SetActiveStrategy(new SetActiveStrategyRequest(newStrategy));
        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _userService.Verify(s => s.UpdatePoints(now, "ByAttractionType"), Times.Once());
        _configService.Verify(s => s.SetRankingStrategy(newStrategy), Times.Once());
    }

    [TestMethod]
    public void GetAllStrategies_ReturnsOk()
    {
        var result = _controller.GetStrategies(null);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _configService.Verify(s => s.GetAllStrategiesOrActive(null), Times.Once());
    }

    [TestMethod]
    public void GetDailyRanking_ReturnsOk()
    {
        var date = DateTime.Today;
        var activeStrategy = "ByCombo";
        _configService.Setup(s => s.GetConfigurationTime()).Returns(date);
        _configService.Setup(s => s.GetActiveStrategy()).Returns("ByCombo");
        var result = _controller.GetDailyRanking();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _userService.Verify(s => s.GetPointRanking(date, activeStrategy), Times.Once());
    }
}
