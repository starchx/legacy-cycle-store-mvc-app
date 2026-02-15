using System.Net;
using System.Text.Json;
using CycleStore.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace CycleStore.Web.Middleware;

/// <summary>
/// Global exception handling middleware that returns RFC 7807 ProblemDetails responses
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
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

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = HttpStatusCode.InternalServerError;
        ProblemDetails problemDetails;

        switch (exception)
        {
            case FluentValidation.ValidationException fluentValidationException:
                statusCode = HttpStatusCode.BadRequest;
                var validationErrors = fluentValidationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                problemDetails = new ValidationProblemDetails(validationErrors)
                {
                    Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    Title = "One or more validation errors occurred.",
                    Status = (int)statusCode,
                    Instance = context.Request.Path,
                    Detail = "Please refer to the errors property for additional details."
                };
                break;

            case ValidationException customValidationException:
                statusCode = HttpStatusCode.BadRequest;
                problemDetails = new ValidationProblemDetails(customValidationException.Errors)
                {
                    Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    Title = "One or more validation errors occurred.",
                    Status = (int)statusCode,
                    Instance = context.Request.Path,
                    Detail = customValidationException.Message
                };
                break;

            case NotFoundException notFoundException:
                statusCode = HttpStatusCode.NotFound;
                problemDetails = new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                    Title = "Resource Not Found",
                    Status = (int)statusCode,
                    Instance = context.Request.Path,
                    Detail = notFoundException.Message
                };
                break;

            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Unauthorized;
                problemDetails = new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc7235#section-3.1",
                    Title = "Unauthorized",
                    Status = (int)statusCode,
                    Instance = context.Request.Path,
                    Detail = "You are not authorized to access this resource."
                };
                break;

            case InvalidOperationException invalidOperationException:
                statusCode = HttpStatusCode.BadRequest;
                problemDetails = new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    Title = "Invalid Operation",
                    Status = (int)statusCode,
                    Instance = context.Request.Path,
                    Detail = invalidOperationException.Message
                };
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError;
                problemDetails = new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                    Title = "Internal Server Error",
                    Status = (int)statusCode,
                    Instance = context.Request.Path,
                    Detail = _environment.IsDevelopment()
                        ? exception.Message
                        : "An error occurred while processing your request."
                };

                // Include stack trace in development mode
                if (_environment.IsDevelopment())
                {
                    problemDetails.Extensions["stackTrace"] = exception.StackTrace;
                    problemDetails.Extensions["exceptionType"] = exception.GetType().Name;
                }
                break;
        }

        // Add correlation ID for request tracing
        if (context.Items.TryGetValue("CorrelationId", out var correlationId))
        {
            problemDetails.Extensions["correlationId"] = correlationId;
        }

        // Add timestamp
        problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _environment.IsDevelopment()
        };

        var result = JsonSerializer.Serialize(problemDetails, options);
        return context.Response.WriteAsync(result);
    }
}
