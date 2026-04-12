using HolidAI.BuildingBlocks.Common.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HolidAI.BuildingBlocks.Common;

public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
{
    private readonly Dictionary<Type, Action<ExceptionContext>> _handlers = new()
    {
        { typeof(CustomValidationException), HandleValidationException },
        { typeof(NotFoundException), HandleNotFoundException },
        { typeof(ActionForbiddenException), HandleActionForbiddenException },
        { typeof(UnauthorizedAccessException), HandleUnauthorizedAccessException },
        { typeof(InvalidOperationException), HandleInvalidOperationException }
    };

    public override void OnException(ExceptionContext context)
    {
        var type = context.Exception.GetType();

        if (_handlers.TryGetValue(type, out var handler))
            handler.Invoke(context);
        else
            HandleUnknownException(context);

        context.ExceptionHandled = true;
    }

    private static void HandleValidationException(ExceptionContext context)
    {
        var exception = (CustomValidationException)context.Exception;

        context.Result = new ObjectResult(new ValidationProblemDetails(exception.Errors)
        {
            Title = exception.Summary,
            Status = StatusCodes.Status422UnprocessableEntity,
            Detail = exception.ValidatorName
        })
        {
            StatusCode = StatusCodes.Status422UnprocessableEntity
        };
    }

    private static void HandleNotFoundException(ExceptionContext context)
    {
        context.Result = new ObjectResult(new ProblemDetails
        {
            Title = "Resource not found.",
            Status = StatusCodes.Status404NotFound,
            Detail = context.Exception.Message
        })
        {
            StatusCode = StatusCodes.Status404NotFound
        };
    }

    private static void HandleActionForbiddenException(ExceptionContext context)
    {
        var exception = (ActionForbiddenException)context.Exception;

        context.Result = new ObjectResult(new ProblemDetails
        {
            Title = exception.ErrorCode,
            Status = StatusCodes.Status403Forbidden
        })
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
    }

    private static void HandleUnauthorizedAccessException(ExceptionContext context)
    {
        context.Result = new ObjectResult(new ProblemDetails
        {
            Title = "Unauthorized.",
            Status = StatusCodes.Status401Unauthorized
        })
        {
            StatusCode = StatusCodes.Status401Unauthorized
        };
    }

    private static void HandleInvalidOperationException(ExceptionContext context)
    {
        context.Result = new ObjectResult(new ProblemDetails
        {
            Title = "Invalid operation.",
            Status = StatusCodes.Status400BadRequest,
            Detail = context.Exception.Message
        })
        {
            StatusCode = StatusCodes.Status400BadRequest
        };
    }

    private static void HandleUnknownException(ExceptionContext context)
    {
        context.Result = new ObjectResult(new ProblemDetails
        {
            Title = "An unexpected error occurred.",
            Status = StatusCodes.Status500InternalServerError,
            Detail = context.Exception.ToString()
        })
        {
            StatusCode = StatusCodes.Status500InternalServerError
        };
    }
}
