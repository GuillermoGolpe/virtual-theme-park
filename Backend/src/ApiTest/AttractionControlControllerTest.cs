using Api.Controllers;
using DTO.Request;
using Moq;
using Services.Interfaces;

namespace ApiTest;

[TestClass]
public class AttractionControlControllerTest
{
    private Mock<IAttractionControlService> _attractionControlService = null!;
    private Mock<ISystemConfigurationService> _configService = null!;
    private AttractionControlController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _attractionControlService = new Mock<IAttractionControlService>();
        _configService = new Mock<ISystemConfigurationService>();
        _controller = new AttractionControlController(
                _attractionControlService.Object,
                _configService.Object);
    }

    [TestMethod]
    public void GetAllVisitors_CallsGetVisitors()
    {
        var attractionId = Guid.NewGuid();
        _controller.GetAllVisitors(attractionId);
        _attractionControlService.Verify(s => s.GetVisitors(attractionId), Times.Once());
    }

    [TestMethod]
    public void GetUserIntoAttraction_CallsGetIntoAttraction()
    {
        var attractionId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var today = DateTime.Today;
        _configService.Setup(s => s.GetConfigurationTime()).Returns(today);
        _controller.GetUserIntoAttraction(attractionId, true, new IdRequest(userId));
        _attractionControlService.Verify(s =>
                s.EnterByTicketOrNotManagement(userId, attractionId, today, true), Times.Once());
    }

    [TestMethod]
    public void GetUserOutOfAttraction_CallsLeaveAttraction()
    {
        var attractionId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _controller.GetUserOutOfAttraction(attractionId, userId);

        _attractionControlService.Verify(s =>
            s.LeaveAttraction(userId, attractionId), Times.Once());
    }

    [TestMethod]
    public void GetUseReportOfAttractionBetweenTwoDates()
    {
        var attractionId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var today = DateTime.Today;
        var yesterday = DateTime.Today.AddDays(-1);
        _controller.GetUseReport(attractionId, new DateSpanRequest(yesterday, today));
        _attractionControlService.Verify(s =>
            s.UseReportBetweenTwoDates(attractionId, yesterday, today), Times.Once());
    }
}
