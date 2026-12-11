using System.Security.Claims;

using Api.Filters;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Route("users")]
public class UserController(IUserService service) : ControllerBase
{
    private readonly IUserService _service = service;

    private void TryGetContextUserId(out Guid id)
    {
        var idString = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        _ = Guid.TryParse(idString, out id);
    }

    [HttpPost("signUp")]
    [ProducesResponseType(typeof(SignupResponse), StatusCodes.Status201Created)]
    public ActionResult SignUp([FromBody] CreateVisitorRequest request)
    {
        var id = _service.CreateVisitor(request, out var firstUser);
        return CreatedAtAction(nameof(GetUserById), new { id = id }, new SignupResponse(firstUser));
    }

    [ServiceFilter<AuthenticationFilter>]
    [HttpPut]
    [ProducesResponseType(typeof(IdResponse), StatusCodes.Status200OK)]
    public ActionResult<IdResponse> UserModifiesThemselves(
            [FromBody] ModifyUserRequest request)
    {
        TryGetContextUserId(out var id);
        _service.Modify(id, request);
        return Ok(new IdResponse(id));
    }

    [HttpPost]
    [ServiceFilter<AuthenticationFilter>]
    [AuthorizationFilter("Admin")]
    public ActionResult CreateUser([FromBody] AdminCreateUserRequest request)
    {
        var id = _service.CreateUserAsAdmin(request);
        return CreatedAtAction(nameof(GetUserById), new { id = id },
            new { Message = "User created", Id = id, });
    }

    [ServiceFilter<AuthenticationFilter>]
    [AuthorizationFilter("Admin")]
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GetUserResponse>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<GetUserResponse>> GetUsers()
    {
        return Ok(_service.GetUsersResponse());
    }

    [ServiceFilter<AuthenticationFilter>]
    [AuthorizationFilter("Admin")]
    [HttpGet("{id}", Name = "GetUserById")]
    [ProducesResponseType(typeof(GetUserResponse), StatusCodes.Status200OK)]
    public ActionResult<GetUserResponse> GetUserById([FromRoute] Guid id)
    {
        return Ok(_service.GetUserResponseById(id));
    }

    [ServiceFilter<AuthenticationFilter>]
    [HttpGet("me", Name = "GetCurrentUser")]
    [ProducesResponseType(typeof(GetUserResponse), StatusCodes.Status200OK)]
    public ActionResult<GetUserResponse> GetCurrentUser()
    {
        TryGetContextUserId(out var id);
        return Ok(_service.GetUserPersonalProfileResponseById(id));
    }
}
