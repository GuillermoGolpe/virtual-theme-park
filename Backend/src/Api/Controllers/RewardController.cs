using System.Security.Claims;

using Api.Filters;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Route("rewards")]
[ServiceFilter<AuthenticationFilter>]
public class RewardController(
        IRewardService rewardService,
        ISystemConfigurationService configService) : ControllerBase
{
    private readonly IRewardService _rewardService = rewardService;
    private readonly ISystemConfigurationService _configService = configService;

    private void TryGetContextUserId(out Guid id)
    {
        var idString = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        _ = Guid.TryParse(idString, out id);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetRewardResponse), StatusCodes.Status200OK)]
    public ActionResult<GetRewardResponse> GetReward([FromRoute] Guid id)
    {
        return Ok(_rewardService.GetRewardById(id));
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GetRewardResponse>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<GetRewardResponse>> GetRewards()
    {
        return Ok(_rewardService.GetRewards());
    }

    [HttpPost]
    [AuthorizationFilter("Admin")]
    [ProducesResponseType(typeof(IdResponse), StatusCodes.Status201Created)]
    public ActionResult AddReward([FromBody] CreateRewardRequest request)
    {
        var id = _rewardService.AddReward(request);
        return CreatedAtAction(nameof(GetReward), new { id = id }, new IdResponse(id));
    }

    [HttpPost("{rewardId}")]
    [AuthorizationFilter("Visitor")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult PurchaseReward([FromRoute] Guid rewardId)
    {
        TryGetContextUserId(out var userId);
        DateTime currentTime = _configService.GetConfigurationTime();
        _rewardService.PurchaseReward(userId, rewardId, currentTime);

        return Ok(new { Message = "Success", StatusCode = StatusCodes.Status200OK });
    }
}
