using System.Net;
using System.Text.Json;
using CycleStore.Application.Common.Exceptions;

namespace CycleStore.Web.Middleware;

/// <summary>
/// Global exception handling middleware
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var result = string.Empty;
        IDictionary<string, string[]> errors = new Dictionary<string, string[]>();

        switch (exception)
        {
            case FluentValidation.ValidationException fluentValidationException:
                code = HttpStatusCode.BadRequest;
                errors = fluentValidationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );
                result = JsonSerializer.Serialize(new
                {
                    title = "Validation Error",
                    status = (int)code,
                    errors
                });
                break;

            case ValidationException customValidationException:
                code = HttpStatusCode.BadRequest;
                errors = customValidationException.Errors;
                result = JsonSerializer.Serialize(new
                {
                    title = "One or more validation errors occurred",
                    status = (int)code,
                    errors
                });
                break;

            case NotFoundException notFoundException:
                code = HttpStatusCode.NotFound;
                result = JsonSerializer.Serialize(new
                {
                    title = "Resource Not Found",
                    status = (int)code,
                    detail = notFoundException.Message
                });
                break;

            case UnauthorizedAccessException:
                code = HttpStatusCode.Unauthorized;
                result = JsonSerializer.Serialize(new
                {
                    title = "Unauthorized",
                    status = (int)code,
                    detail = "You are not authorized to access this resource"
                });
                break;

            case InvalidOperationException invalidOperationException:
                code = HttpStatusCode.BadRequest;
                result = JsonSerializer.Serialize(new
                {
                    title = "Invalid Operation",
                    status = (int)code,
                    detail = invalidOperationException.Message
                });
                break;

            default:
                result = JsonSerializer.Serialize(new
                {
                    title = "Internal Server Error",
                    status = (int)code,
                    detail = "An error occurred while processing your request"
                });
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        return context.Response.WriteAsync(result);
    }
}
