using Api.Controllers;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace ApiTest;

[TestClass]
public class SpecialEventControllerTest
{
    private Mock<ISpecialEventService> _service = null!;
    private SpecialEventController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _service = new Mock<ISpecialEventService>();
        _controller = new SpecialEventController(_service.Object);
    }

    [TestMethod]
    public void GetSpecialEventById_ReturnsOk()
    {
        var id = Guid.NewGuid();
        var result = _controller.GetEvent(id);

        Assert.IsInstanceOfType<ActionResult<GetEventResponse>>(result);
        _service.Verify(s => s.GetEventDTOById(id), Times.Once());
    }

    [TestMethod]
    public void DeleteSpecialEvent_ReturnsNoContent()
    {
        var id = Guid.NewGuid();
        var result = _controller.DeleteEvent(id);

        Assert.IsInstanceOfType<NoContentResult>(result);
        _service.Verify(s => s.DeleteSpecialEvent(id), Times.Once());
    }

    [TestMethod]
    public void GetSpecialEvents_ReturnsOk()
    {
        var result = _controller.GetEvents();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _service.Verify(s => s.GetEvents(), Times.Once());
    }

    [TestMethod]
    public void AddSpecialEvent_ReturnsCAATResponse()
    {
        var @event = new CreateSpecialEventRequest("name", 10.0m, 10, DateTime.Today);
        var result = _controller.CreateEvent(@event);

        Assert.IsInstanceOfType<CreatedAtActionResult>(result.Result);
        _service.Verify(s => s.AddSpecialEvent(@event), Times.Once());
    }

    [TestMethod]
    public void AddAttraction_CallsAddAttractionToEvent()
    {
        var eventId = Guid.NewGuid();
        var attractionId = Guid.NewGuid();
        var result = _controller.AddAttraction(eventId, new IdRequest(attractionId));

        _service.Verify(s => s.AddAttractionToEvent(eventId, attractionId),
                Times.Once());
    }

    [TestMethod]
    public void DeleteAttraction_CallsRemoveAttractionToEvent()
    {
        var eventId = Guid.NewGuid();
        var attractionId = Guid.NewGuid();
        var result = _controller.DeleteAttraction(eventId, new IdRequest(attractionId));

        _service.Verify(s => s.RemoveAttractionFromEvent(eventId, attractionId),
                Times.Once());
    }

    [TestMethod]
    public void GetAttractions_CallsGetEventAttractions()
    {
        var eventId = Guid.NewGuid();
        var result = _controller.GetAttractions(eventId);

        _service.Verify(s => s.GetEventAttractions(eventId),
                Times.Once());
    }
}
