using Api.Controllers;
using DTO.Request;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace ApiTest;

[TestClass]
public class AttractionControllerTest
{
    private Mock<IAttractionService> _service = null!;
    private Mock<ISystemConfigurationService> _configService = null!;
    private AttractionController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _service = new Mock<IAttractionService>();
        _configService = new Mock<ISystemConfigurationService>();
        _controller = new AttractionController(_service.Object, _configService.Object);
    }

    [TestMethod]
    public void GetAttractions_ReturnsOk()
    {
        _configService.Setup(s => s.GetConfigurationTime())
            .Returns(It.IsAny<DateTime>());

        _service.Setup(s => s.GetAttractions(It.IsAny<DateTime>()))
            .Returns([]);

        var result = _controller.GetAllAttractions();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _service.Verify(s => s.GetAttractions(It.IsAny<DateTime>()), Times.Once());
    }

    [TestMethod]
    public void GetAttractionById_ReturnsOk()
    {
        var id = Guid.NewGuid();
        var result = _controller.GetAttraction(id);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _service.Verify(s => s.GetAttractionResponseById(id), Times.Once());
    }

    [TestMethod]
    public void AddAttraction_ReturnsCAAT()
    {
        var attraction = new CreateAttractionRequest("name", "Rollercoaster", 10, 10, "description");
        var result = _controller.CreateAttraction(attraction);

        Assert.IsInstanceOfType<CreatedAtActionResult>(result.Result);
        _service.Verify(s => s.AddAttraction(attraction), Times.Once());
    }

    [TestMethod]
    public void DeleteAttraction_ReturnsNoContent()
    {
        var id = Guid.NewGuid();
        var result = _controller.DeleteAttraction(id);

        Assert.IsInstanceOfType<NoContentResult>(result);
        _service.Verify(s => s.DeleteAttraction(id), Times.Once());
    }

    [TestMethod]
    public void UpdateAttraction_ReturnsOk()
    {
        var id = Guid.NewGuid();
        var newName = "Updated Test";
        var newType = "Show";
        uint newMinAge = 12;
        uint newCapacity = 0;
        var newDescription = "Updated description.";

        var attrParams = new ModifyAttractionParamsRequest(
            newName,
            newType,
            newMinAge,
            newCapacity,
            newDescription);

        var result = _controller.ModifyAttraction(id, attrParams);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _service.Verify(s => s.Modify(id, attrParams), Times.Once());
    }

    [TestMethod]
    public void AddIncident()
    {
        var id = Guid.NewGuid();
        var incident = "incident";

        var expectedTime = DateTime.Today;

        _configService
            .Setup(s => s.GetConfigurationTime())
            .Returns(expectedTime);

        _controller.AddIncident(id, incident);

        _service.Verify(s => s.AddIncident(
                id,
                incident,
                expectedTime),
            Times.Once());
    }

    [TestMethod]
    public void DeleteIncident()
    {
        var id = Guid.NewGuid();
        var incident = "incident";
        var expectedTime = DateTime.Today;

        _configService
            .Setup(s => s.GetConfigurationTime())
            .Returns(expectedTime);

        _controller.DeleteIncident(id, incident);
        _service.Verify(s => s.ConcludeIncident(id, incident, expectedTime), Times.Once());
    }

    [TestMethod]
    public void AddMaintenance_ReturnsOk()
    {
        var attractionId = Guid.NewGuid();
        var pm = new CreatePreventiveMaintenanceRequest(DateTime.Now, 10, "description");

        _controller.AddMaintenance(attractionId, pm);
        _service.Verify(s => s.AddMaintenance(attractionId, pm), Times.Once());
    }
}
