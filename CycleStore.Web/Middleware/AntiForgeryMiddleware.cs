using Microsoft.AspNetCore.Antiforgery;

namespace CycleStore.Web.Middleware;

/// <summary>
/// Middleware to validate anti-forgery tokens for state-changing operations
/// </summary>
public class AntiForgeryMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IAntiforgery _antiforgery;
    private readonly ILogger<AntiForgeryMiddleware> _logger;

    // HTTP methods that modify state and require anti-forgery tokens
    private static readonly HashSet<string> StateChangingMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "POST", "PUT", "DELETE", "PATCH"
    };

    // Endpoints that are exempt from anti-forgery validation (e.g., API endpoints with JWT auth)
    private static readonly HashSet<string> ExemptPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/",
        "/health",
        "/swagger"
    };

    public AntiForgeryMiddleware(
        RequestDelegate next,
        IAntiforgery antiforgery,
        ILogger<AntiForgeryMiddleware> logger)
    {
        _next = next;
        _antiforgery = antiforgery;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        var method = context.Request.Method;

        // Check if this request requires anti-forgery validation
        if (StateChangingMethods.Contains(method) && !IsExemptPath(path))
        {
            try
            {
                // Validate the anti-forgery token
                await _antiforgery.ValidateRequestAsync(context);
                _logger.LogDebug("Anti-forgery token validated successfully for {Method} {Path}", method, path);
            }
            catch (AntiforgeryValidationException ex)
            {
                _logger.LogWarning(ex, "Anti-forgery token validation failed for {Method} {Path} from IP {IP}",
                    method, path, context.Connection.RemoteIpAddress);

                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/problem+json";

                var problemDetails = new
                {
                    type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    title = "Bad Request",
                    status = 400,
                    detail = "The anti-forgery token is invalid or missing. Please refresh the page and try again.",
                    instance = path
                };

                await context.Response.WriteAsJsonAsync(problemDetails);
                return;
            }
        }

        await _next(context);
    }

    private static bool IsExemptPath(string path)
    {
        return ExemptPaths.Any(exemptPath => path.StartsWith(exemptPath, StringComparison.OrdinalIgnoreCase));
    }
}

/// <summary>
/// Extension method to register AntiForgeryMiddleware
/// </summary>
public static class AntiForgeryMiddlewareExtensions
{
    public static IApplicationBuilder UseAntiForgeryValidation(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<AntiForgeryMiddleware>();
    }
}
