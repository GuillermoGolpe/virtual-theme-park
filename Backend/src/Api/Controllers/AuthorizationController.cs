using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthorizationController(
        ITokenService tokenService,
        IUserService userService) : ControllerBase
{
    private readonly ITokenService _tokenService = tokenService;
    private readonly IUserService _userService = userService;

    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    public ActionResult<TokenResponse> Login([FromBody] LoginRequest loginRequest)
    {
        var user = _userService.GetUserByEmailPassword(loginRequest.Email, loginRequest.Password);
        return Ok(new TokenResponse(_tokenService.GenerateToken(user)));
    }
}
