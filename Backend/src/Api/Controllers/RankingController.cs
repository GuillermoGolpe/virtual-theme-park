using Api.Filters;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Route("ranking")]
[ServiceFilter<AuthenticationFilter>]
[AuthorizationFilter("Admin")]
public class RankingController(
        ISystemConfigurationService configService,
        IUserService userService)
    : ControllerBase
{
    private readonly ISystemConfigurationService _configService = configService;
    private readonly IUserService _userService = userService;

    [HttpGet("strategies")]
    [ProducesResponseType(typeof(IEnumerable<GetStrategyResponse>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<GetStrategyResponse>> GetStrategies(
            [FromQuery] bool? active)
    {
        var result = _configService.GetAllStrategiesOrActive(active);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(GetStrategyResponse), StatusCodes.Status200OK)]
    public ActionResult<GetStrategyResponse> SetActiveStrategy(
        [FromBody] SetActiveStrategyRequest request)
    {
        _userService.UpdatePoints(date: _configService.GetConfigurationTime(), _configService.GetActiveStrategy());
        _configService.SetRankingStrategy(request.StrategyType);

        return Ok(new GetStrategyResponse(request.StrategyType));
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UserRankingResponse>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<UserRankingResponse>> GetDailyRanking()
    {
        var result = _userService.GetPointRanking(_configService.GetConfigurationTime(),
            _configService.GetActiveStrategy());
        return Ok(result);
    }
}
