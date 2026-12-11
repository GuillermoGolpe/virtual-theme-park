using Api.Filters;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Route("specialevents")]
[ServiceFilter<AuthenticationFilter>]
public class SpecialEventController(ISpecialEventService service) : ControllerBase
{
    private readonly ISpecialEventService _service = service;

    [AuthorizationFilter("Admin")]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetEventResponse), StatusCodes.Status200OK)]
    public ActionResult<GetEventResponse> GetEvent([FromRoute] Guid id)
    {
        var @event = _service.GetEventDTOById(id);
        return Ok(@event);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GetEventResponse>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<GetEventResponse>> GetEvents()
    {
        var events = _service.GetEvents();
        return Ok(events);
    }

    [AuthorizationFilter("Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(IdResponse), StatusCodes.Status201Created)]
    public ActionResult<IdResponse> CreateEvent([FromBody] CreateSpecialEventRequest request)
    {
        var setId = _service.AddSpecialEvent(request);
        return CreatedAtAction(nameof(GetEvent), new { id = setId }, new IdResponse(setId));
    }

    [AuthorizationFilter("Admin")]
    [HttpDelete("{id}")]
    public NoContentResult DeleteEvent([FromRoute] Guid id)
    {
        _service.DeleteSpecialEvent(id);
        return new NoContentResult();
    }

    [AuthorizationFilter("Admin")]
    [HttpPost("{id}/attractions")]
    public OkObjectResult AddAttraction(
            [FromRoute] Guid id,
            [FromBody] IdRequest attractionIdRequest)
    {
        _service.AddAttractionToEvent(id, attractionIdRequest.Id);
        return new OkObjectResult(new { Message = "Success", StatusCode = StatusCodes.Status200OK });
    }

    [AuthorizationFilter("Admin")]
    [HttpDelete("{id}/attractions")]
    public OkObjectResult DeleteAttraction(
            [FromRoute] Guid id,
            [FromQuery] IdRequest attractionIdRequest)
    {
        _service.RemoveAttractionFromEvent(id, attractionIdRequest.Id);
        return new OkObjectResult(new { Message = "Success", StatusCode = StatusCodes.Status200OK });
    }

    [AuthorizationFilter("Admin")]
    [HttpGet("{id}/attractions")]
    [ProducesResponseType(typeof(AttractionListResponse), StatusCodes.Status200OK)]
    public ActionResult<AttractionListResponse> GetAttractions([FromRoute] Guid id)
    {
        return Ok(_service.GetEventAttractions(id));
    }
}
