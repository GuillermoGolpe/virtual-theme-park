using System.Net;
using Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Filters;

public class ExceptionFilter : IExceptionFilter
{
    private static HttpStatusCode GetErrorCode(Exception exception)
        => exception switch
        {
            AttractionNotFoundException => HttpStatusCode.NotFound,
            IncidentNotFoundException => HttpStatusCode.NotFound,
            SpecialEventNotFoundException => HttpStatusCode.NotFound,
            TicketNotFoundException => HttpStatusCode.NotFound,
            UserNotFoundException => HttpStatusCode.NotFound,
            RewardNotFoundException => HttpStatusCode.NotFound,
            AttractionUnavailableException => HttpStatusCode.Conflict,
            CapacityFullException => HttpStatusCode.Conflict,
            InvalidTimeConfigurationException => HttpStatusCode.Conflict,
            DuplicateUserException => HttpStatusCode.Conflict,
            DuplicateIncidentException => HttpStatusCode.Conflict,
            InvalidAttractionConditionsException => HttpStatusCode.BadRequest,
            InvalidRankingStrategyException => HttpStatusCode.BadRequest,
            InvalidRoleException => HttpStatusCode.BadRequest,
            InvalidTicketException => HttpStatusCode.BadRequest,
            InvalidTokenConfigException => HttpStatusCode.BadRequest,
            InvalidVisitorConditionsException => HttpStatusCode.BadRequest,
            InvalidRewardConditionsException => HttpStatusCode.BadRequest,
            NullBirthDateException => HttpStatusCode.BadRequest,
            NullIncidentException => HttpStatusCode.BadRequest,
            UnauthorizedException => HttpStatusCode.Unauthorized,
            InvalidDateRangeException => HttpStatusCode.BadRequest,
            _ => HttpStatusCode.InternalServerError,
        };

    public void OnException(ExceptionContext context)
    {
        context.Result = new ObjectResult(new
        {
            Message = context.Exception.Message ?? string.Empty,
            StatusCode = (int)GetErrorCode(context.Exception),
        })
        {
            StatusCode = (int)GetErrorCode(context.Exception),
        };
        context.ExceptionHandled = true;
    }
}
