using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Route("time")]
public class SystemTimeController(ISystemConfigurationService timeProviderService) : ControllerBase
{
    private readonly ISystemConfigurationService _service = timeProviderService;

    [HttpGet]
    [ProducesResponseType(typeof(GetTimeResponse), StatusCodes.Status200OK)]
    public ActionResult<GetTimeResponse> GetTime()
    {
        var formattedTime = _service.GetTimeInFormat();
        return Ok(new GetTimeResponse(formattedTime));
    }

    [HttpPost]
    [ProducesResponseType(typeof(SetTimeResponse), StatusCodes.Status200OK)]
    public ActionResult<SetTimeResponse> SetTime([FromBody] string newTime)
    {
        _service.SetConfigurationTime(newTime);
        return Ok(new SetTimeResponse(newTime));
    }
}
