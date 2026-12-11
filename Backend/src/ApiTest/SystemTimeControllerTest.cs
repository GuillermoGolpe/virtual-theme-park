using Api.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace ApiTest;

[TestClass]
public class SystemTimeControllerTest
{
    private Mock<ISystemConfigurationService> _mockTimeProviderService = null!;
    private SystemTimeController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockTimeProviderService = new Mock<ISystemConfigurationService>();
        _controller = new SystemTimeController(_mockTimeProviderService.Object);
    }

    [TestMethod]
    public void GetSystemTime_ReturnsOkResultWithCurrentTime()
    {
        var expectedTime = "2026-09-02T14:45";
        _mockTimeProviderService.Setup(s => s.GetTimeInFormat()).Returns(expectedTime);

        var result = _controller.GetTime();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _mockTimeProviderService.Verify(s => s.GetTimeInFormat(), Times.Once());
    }

    [TestMethod]
    public void SetSystemTime_ReturnsOkResult()
    {
        var newTime = "2026-10-01T16:15";

        var result = _controller.SetTime(newTime);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _mockTimeProviderService.Verify(s => s.SetConfigurationTime(newTime), Times.Once());
    }
}
