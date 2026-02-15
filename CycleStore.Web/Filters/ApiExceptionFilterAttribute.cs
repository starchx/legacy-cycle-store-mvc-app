using System.Net;
using CycleStore.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CycleStore.Web.Filters;

/// <summary>
/// Exception filter for API controllers to handle exceptions and return appropriate HTTP status codes
/// </summary>
public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
{
    private readonly ILogger<ApiExceptionFilterAttribute> _logger;
    private readonly IDictionary<Type, Action<ExceptionContext>> _exceptionHandlers;

    public ApiExceptionFilterAttribute(ILogger<ApiExceptionFilterAttribute> logger)
    {
        _logger = logger;

        // Register known exception types and handlers
        _exceptionHandlers = new Dictionary<Type, Action<ExceptionContext>>
        {
            { typeof(FluentValidation.ValidationException), HandleFluentValidationException },
            { typeof(CycleStore.Application.Common.Exceptions.ValidationException), HandleCustomValidationException },
            { typeof(NotFoundException), HandleNotFoundException },
            { typeof(UnauthorizedAccessException), HandleUnauthorizedAccessException },
            { typeof(InvalidOperationException), HandleInvalidOperationException }
        };
    }

    public override void OnException(ExceptionContext context)
    {
        HandleException(context);
        base.OnException(context);
    }

    private void HandleException(ExceptionContext context)
    {
        Type type = context.Exception.GetType();

        if (_exceptionHandlers.ContainsKey(type))
        {
            _exceptionHandlers[type].Invoke(context);
            return;
        }

        // Check if it's a derived type
        foreach (var handler in _exceptionHandlers)
        {
            if (handler.Key.IsAssignableFrom(type))
            {
                handler.Value.Invoke(context);
                return;
            }
        }

        // Default handler for unhandled exceptions
        HandleUnknownException(context);
    }

    private void HandleFluentValidationException(ExceptionContext context)
    {
        var exception = (FluentValidation.ValidationException)context.Exception;

        var errors = exception.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        var details = new ValidationProblemDetails(errors)
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Title = "One or more validation errors occurred.",
            Status = (int)HttpStatusCode.BadRequest
        };

        context.Result = new BadRequestObjectResult(details);
        context.ExceptionHandled = true;

        _logger.LogWarning(exception, "FluentValidation exception occurred");
    }

    private void HandleCustomValidationException(ExceptionContext context)
    {
        var exception = (CycleStore.Application.Common.Exceptions.ValidationException)context.Exception;

        var details = new ValidationProblemDetails(exception.Errors)
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Title = "One or more validation errors occurred.",
            Status = (int)HttpStatusCode.BadRequest
        };

        context.Result = new BadRequestObjectResult(details);
        context.ExceptionHandled = true;

        _logger.LogWarning(exception, "Custom validation exception occurred");
    }

    private void HandleNotFoundException(ExceptionContext context)
    {
        var exception = (NotFoundException)context.Exception;

        var details = new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
            Title = "The specified resource was not found.",
            Detail = exception.Message,
            Status = (int)HttpStatusCode.NotFound
        };

        context.Result = new NotFoundObjectResult(details);
        context.ExceptionHandled = true;

        _logger.LogWarning(exception, "Resource not found: {Message}", exception.Message);
    }

    private void HandleUnauthorizedAccessException(ExceptionContext context)
    {
        var details = new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7235#section-3.1",
            Title = "Unauthorized",
            Detail = "You are not authorized to access this resource.",
            Status = (int)HttpStatusCode.Unauthorized
        };

        context.Result = new UnauthorizedObjectResult(details);
        context.ExceptionHandled = true;

        _logger.LogWarning(context.Exception, "Unauthorized access attempt");
    }

    private void HandleInvalidOperationException(ExceptionContext context)
    {
        var exception = context.Exception;

        var details = new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Title = "Invalid Operation",
            Detail = exception.Message,
            Status = (int)HttpStatusCode.BadRequest
        };

        context.Result = new BadRequestObjectResult(details);
        context.ExceptionHandled = true;

        _logger.LogWarning(exception, "Invalid operation: {Message}", exception.Message);
    }

    private void HandleUnknownException(ExceptionContext context)
    {
        var details = new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            Title = "An error occurred while processing your request.",
            Status = (int)HttpStatusCode.InternalServerError
        };

        context.Result = new ObjectResult(details)
        {
            StatusCode = (int)HttpStatusCode.InternalServerError
        };

        context.ExceptionHandled = true;

        _logger.LogError(context.Exception, "Unhandled exception occurred: {Message}", context.Exception.Message);
    }
}
