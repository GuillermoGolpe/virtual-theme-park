using System.Security.Claims;

using Api.Filters;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Route("tickets")]
[ServiceFilter<AuthenticationFilter>]
[AuthorizationFilter("Visitor")]
public class TicketController(IAttractionControlService service) : ControllerBase
{
    private readonly IAttractionControlService _service = service;

    private void TryGetContextUserId(out Guid id)
    {
        var idString = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        _ = Guid.TryParse(idString, out id);
    }

    [HttpPost]
    [ProducesResponseType(typeof(IdResponse), StatusCodes.Status201Created)]
    public ActionResult<IdResponse> BuyTicket([FromBody] BuyTicketRequest request)
    {
        TryGetContextUserId(out var userId);
        var result = _service.BuyTicket(userId, request);
        return StatusCode(StatusCodes.Status201Created, new IdResponse(result));
    }

    [HttpGet]
    [ProducesResponseType(typeof(GetUserResponse), StatusCodes.Status200OK)]
    public ActionResult<GetUserResponse> GetTickets()
    {
        TryGetContextUserId(out var id);
        return Ok(_service.GetUserTickets(id));
    }
}
