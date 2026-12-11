using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;

namespace Api.Filters;

public class AuthenticationFilter(TokenValidationParameters validationParams)
    : IAuthorizationFilter
{
    private readonly TokenValidationParameters _validationParams = validationParams;

    public void OnAuthorization(AuthorizationFilterContext filterContext)
    {
        var httpContext = filterContext.HttpContext;
        if(!httpContext.Request.Headers.ContainsKey("Authorization"))
        {
            filterContext.Result = new UnauthorizedResult();
            return;
        }

        var authorizationHeader = httpContext.Request.Headers["Authorization"][0];
        if(authorizationHeader is null ||
            !authorizationHeader.StartsWith("Bearer "))
        {
            filterContext.Result = new UnauthorizedResult();
            return;
        }

        var jwt = authorizationHeader.Substring("Bearer ".Length);
        var tokenHandler = new JwtSecurityTokenHandler();

        if(!tokenHandler.CanReadToken(jwt))
        {
            filterContext.Result = new UnauthorizedResult();
            return;
        }

        _ = tokenHandler.ReadJwtToken(jwt);

        ClaimsPrincipal claimsPrincipal;
        try
        {
            claimsPrincipal = tokenHandler.ValidateToken(
                    jwt,
                    _validationParams,
                    out var validatedToken);
        }
        catch(Exception ex) when(
            ex is SecurityTokenExpiredException
            || ex is SecurityTokenInvalidAudienceException
            || ex is SecurityTokenInvalidIssuerException
            || ex is SecurityTokenSignatureKeyNotFoundException)
        {
            filterContext.Result = new UnauthorizedResult();
            return;
        }

        httpContext.User.AddIdentities(claimsPrincipal.Identities);
    }
}
