using CycleStore.Web.Services.Security;
using System.Security.Claims;

namespace CycleStore.Web.Middleware;

/// <summary>
/// Middleware to authenticate requests using API keys
/// </summary>
public class ApiKeyAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiKeyAuthenticationMiddleware> _logger;
    private const string ApiKeyHeaderName = "X-API-Key";

    // Paths that require API key authentication
    private static readonly HashSet<string> ProtectedPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/external/",
        "/api/integration/"
    };

    public ApiKeyAuthenticationMiddleware(
        RequestDelegate next,
        ILogger<ApiKeyAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IApiKeyService apiKeyService)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Check if this path requires API key authentication
        if (RequiresApiKeyAuthentication(path))
        {
            // Try to get the API key from the header
            if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
            {
                _logger.LogWarning("API key missing for protected endpoint {Path} from IP {IP}",
                    path, context.Connection.RemoteIpAddress);

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/problem+json";

                var problemDetails = new
                {
                    type = "https://tools.ietf.org/html/rfc7235#section-3.1",
                    title = "Unauthorized",
                    status = 401,
                    detail = $"API key is required. Please provide a valid API key in the '{ApiKeyHeaderName}' header.",
                    instance = path
                };

                await context.Response.WriteAsJsonAsync(problemDetails);
                return;
            }

            // Validate the API key
            var (isValid, clientId) = await apiKeyService.ValidateApiKeyAsync(extractedApiKey!);

            if (!isValid || string.IsNullOrEmpty(clientId))
            {
                _logger.LogWarning("Invalid API key used for endpoint {Path} from IP {IP}",
                    path, context.Connection.RemoteIpAddress);

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/problem+json";

                var problemDetails = new
                {
                    type = "https://tools.ietf.org/html/rfc7235#section-3.1",
                    title = "Unauthorized",
                    status = 401,
                    detail = "Invalid or expired API key.",
                    instance = path
                };

                await context.Response.WriteAsJsonAsync(problemDetails);
                return;
            }

            // Add client information to the request context
            var claims = new List<Claim>
            {
                new("client_id", clientId),
                new("auth_method", "api_key"),
                new(ClaimTypes.Name, clientId)
            };

            var identity = new ClaimsIdentity(claims, "ApiKey");
            context.User = new ClaimsPrincipal(identity);

            _logger.LogInformation("API key authenticated successfully for client {ClientId} accessing {Path}",
                clientId, path);
        }

        await _next(context);
    }

    private static bool RequiresApiKeyAuthentication(string path)
    {
        return ProtectedPaths.Any(protectedPath =>
            path.StartsWith(protectedPath, StringComparison.OrdinalIgnoreCase));
    }
}

/// <summary>
/// Extension method to register ApiKeyAuthenticationMiddleware
/// </summary>
public static class ApiKeyAuthenticationMiddlewareExtensions
{
    public static IApplicationBuilder UseApiKeyAuthentication(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ApiKeyAuthenticationMiddleware>();
    }
}
