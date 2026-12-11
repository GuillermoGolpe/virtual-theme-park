using Api.Filters;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Route("attractions")]
[ServiceFilter<AuthenticationFilter>]
public class AttractionControlController(
        IAttractionControlService attractionControlService,
        ISystemConfigurationService configService)
    : ControllerBase
{
    private readonly IAttractionControlService _attractionControlService = attractionControlService;
    private readonly ISystemConfigurationService _configService = configService;

    [AuthorizationFilter("Operator")]
    [HttpGet("{id}/visitors")]
    [ProducesResponseType(typeof(IEnumerable<IdResponse>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<IdResponse>> GetAllVisitors([FromRoute] Guid id)
    {
        return Ok(_attractionControlService.GetVisitors(id));
    }

    [AuthorizationFilter("Admin")]
    [HttpGet("{id}/reports")]
    [ProducesResponseType(typeof(NumberUsesResponse), StatusCodes.Status200OK)]
    public ActionResult<NumberUsesResponse> GetUseReport(
            [FromRoute] Guid id,
            [FromQuery] DateSpanRequest request)
    {
        return Ok(new NumberUsesResponse(_attractionControlService.UseReportBetweenTwoDates(id, request.From, request.To)));
    }

    [AuthorizationFilter("Operator")]
    [HttpPost("{id}/visitors")]
    public ActionResult GetUserIntoAttraction([FromRoute] Guid id, [FromQuery] bool byTicket, [FromBody] IdRequest idRequest)
    {
        _attractionControlService.EnterByTicketOrNotManagement(idRequest.Id, id, _configService.GetConfigurationTime(), byTicket);

        return Ok(new { Message = "Success", StatusCode = StatusCodes.Status200OK });
    }

    [AuthorizationFilter("Operator")]
    [HttpDelete("{id}/visitors")]
    public ActionResult GetUserOutOfAttraction(
        [FromRoute] Guid id,
        [FromQuery] Guid visitorNfc)
    {
        _attractionControlService.LeaveAttraction(visitorNfc, id);
        return Ok(new { Message = "Success", StatusCode = StatusCodes.Status200OK });
    }
}
