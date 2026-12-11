using Api.Filters;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Route("attractions")]
[ServiceFilter<AuthenticationFilter>]
public class AttractionController(IAttractionService service, ISystemConfigurationService configService) : ControllerBase
{
    private readonly IAttractionService _service = service;
    private readonly ISystemConfigurationService _systemConfigurationService = configService;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AttractionResponse>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<AttractionResponse>> GetAllAttractions()
    {
        var attractions = _service.GetAttractions(_systemConfigurationService.GetConfigurationTime());
        return Ok(attractions);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AttractionResponse), StatusCodes.Status201Created)]
    public ActionResult<AttractionResponse> GetAttraction([FromRoute] Guid id)
    {
        var attraction = _service.GetAttractionResponseById(id);
        return Ok(attraction);
    }

    [AuthorizationFilter("Admin")]
    [HttpPost]
    public ActionResult<IdResponse> CreateAttraction(
            [FromBody] CreateAttractionRequest request)
    {
        var setId = _service.AddAttraction(request);
        return CreatedAtAction(nameof(GetAttraction), new { id = setId }, new IdResponse(setId));
    }

    [AuthorizationFilter("Admin")]
    [HttpDelete("{id}")]
    public ActionResult DeleteAttraction([FromRoute] Guid id)
    {
        _service.DeleteAttraction(id);
        return NoContent();
    }

    [AuthorizationFilter("Admin")]
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(AttractionResponse), StatusCodes.Status200OK)]
    public ActionResult<AttractionResponse> ModifyAttraction([FromRoute] Guid id, [FromBody] ModifyAttractionParamsRequest request)
    {
        var result = _service.Modify(id, request);
        return Ok(result);
    }

    [AuthorizationFilter("Operator")]
    [HttpPut("{id}/incidents")]
    public OkObjectResult AddIncident([FromRoute] Guid id, [FromBody] string incident)
    {
        _service.AddIncident(id, incident, _systemConfigurationService.GetConfigurationTime());
        return new OkObjectResult(new { Message = "Success", StatusCode = StatusCodes.Status200OK });
    }

    [AuthorizationFilter("Operator")]
    [HttpDelete("{id}/incidents")]
    public NoContentResult DeleteIncident([FromRoute] Guid id, [FromQuery] string incident)
    {
        _service.ConcludeIncident(id, incident, _systemConfigurationService.GetConfigurationTime());
        return new NoContentResult();
    }

    [AuthorizationFilter("Admin")]
    [HttpPost("{id}/preventinve-maintenances")]
    public OkObjectResult AddMaintenance([FromRoute] Guid id, [FromBody] CreatePreventiveMaintenanceRequest request)
    {
        _service.AddMaintenance(id, request);
        return new OkObjectResult(new { Message = "Success", StatusCode = StatusCodes.Status200OK });
    }
}
