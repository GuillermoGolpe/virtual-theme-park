using System.Security.Claims;

using Api.Filters;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Route("records")]
public class PointRecordController(
        IUserService service,
        ISystemConfigurationService configService) : ControllerBase
{
    private readonly IUserService _service = service;
    private readonly ISystemConfigurationService _configService = configService;

    private void TryGetContextUserId(out Guid id)
    {
        var idString = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        _ = Guid.TryParse(idString, out id);
    }

    [ServiceFilter(typeof(AuthenticationFilter))]
    [AuthorizationFilter("Visitor")]
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PointRecordResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<IEnumerable<PointRecordResponse>> GetUserPointRecords()
    {
        TryGetContextUserId(out var userId);
        var today = _configService.GetConfigurationTime();
        var strategy = _configService.GetActiveStrategy();
        return Ok(_service.GetUserPointRecords(userId, today, strategy));
    }
}
