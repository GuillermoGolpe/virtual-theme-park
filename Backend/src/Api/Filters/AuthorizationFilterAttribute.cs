using System.Net;
using System.Security.Claims;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Filters;

public class AuthorizationFilterAttribute(string role)
    : Attribute, IAuthorizationFilter
{
    private readonly string _role = role;

    public void OnAuthorization(AuthorizationFilterContext filterContext)
    {
        var user = filterContext.HttpContext.User;

        if(!user.HasClaim(ClaimTypes.Role, _role))
        {
            filterContext.Result = new ObjectResult(new
            {
                Message = "You are not authorized for this action",
                StatusCode = (int)HttpStatusCode.Forbidden,
            })
            {
                StatusCode = (int)HttpStatusCode.Forbidden,
            };
        }
    }
}
