using Microsoft.Extensions.Primitives;

namespace CycleStore.Web.Middleware;

/// <summary>
/// Middleware to add security headers to HTTP responses
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SecurityHeadersMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public SecurityHeadersMiddleware(
        RequestDelegate next,
        ILogger<SecurityHeadersMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Add security headers before processing the request
        AddSecurityHeaders(context);

        await _next(context);
    }

    private void AddSecurityHeaders(HttpContext context)
    {
        var headers = context.Response.Headers;

        // X-Content-Type-Options: Prevents MIME type sniffing
        if (!headers.ContainsKey("X-Content-Type-Options"))
        {
            headers.Append("X-Content-Type-Options", "nosniff");
        }

        // X-Frame-Options: Prevents clickjacking attacks
        if (!headers.ContainsKey("X-Frame-Options"))
        {
            headers.Append("X-Frame-Options", "DENY");
        }

        // X-XSS-Protection: Enables XSS filter in older browsers
        if (!headers.ContainsKey("X-XSS-Protection"))
        {
            headers.Append("X-XSS-Protection", "1; mode=block");
        }

        // Referrer-Policy: Controls referrer information
        if (!headers.ContainsKey("Referrer-Policy"))
        {
            headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
        }

        // Permissions-Policy: Controls browser features and APIs
        if (!headers.ContainsKey("Permissions-Policy"))
        {
            headers.Append("Permissions-Policy",
                "accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()");
        }

        // Content-Security-Policy: Mitigates XSS and data injection attacks
        if (!headers.ContainsKey("Content-Security-Policy"))
        {
            var csp = BuildContentSecurityPolicy();
            headers.Append("Content-Security-Policy", csp);
        }

        // Strict-Transport-Security (HSTS): Force HTTPS
        // Only add in production and when using HTTPS
        if (!_environment.IsDevelopment() && context.Request.IsHttps)
        {
            if (!headers.ContainsKey("Strict-Transport-Security"))
            {
                // max-age=31536000 (1 year), includeSubDomains, preload
                headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains; preload");
            }
        }

        // Remove server information headers for security obscurity
        headers.Remove("Server");
        headers.Remove("X-Powered-By");
        headers.Remove("X-AspNet-Version");
        headers.Remove("X-AspNetMvc-Version");

        _logger.LogDebug("Security headers added to response for {Path}", context.Request.Path);
    }

    private string BuildContentSecurityPolicy()
    {
        if (_environment.IsDevelopment())
        {
            // More permissive CSP for development
            return "default-src 'self'; " +
                   "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdnjs.cloudflare.com https://cdn.jsdelivr.net; " +
                   "style-src 'self' 'unsafe-inline' https://cdnjs.cloudflare.com https://fonts.googleapis.com; " +
                   "font-src 'self' https://fonts.gstatic.com https://cdnjs.cloudflare.com; " +
                   "img-src 'self' data: https:; " +
                   "connect-src 'self' http://localhost:* ws://localhost:* wss://localhost:*; " +
                   "frame-ancestors 'none'; " +
                   "base-uri 'self'; " +
                   "form-action 'self'";
        }
        else
        {
            // Strict CSP for production
            return "default-src 'self'; " +
                   "script-src 'self'; " +
                   "style-src 'self'; " +
                   "font-src 'self'; " +
                   "img-src 'self' data: https:; " +
                   "connect-src 'self'; " +
                   "frame-ancestors 'none'; " +
                   "base-uri 'self'; " +
                   "form-action 'self'; " +
                   "upgrade-insecure-requests";
        }
    }
}

/// <summary>
/// Extension method to register SecurityHeadersMiddleware
/// </summary>
public static class SecurityHeadersMiddlewareExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<SecurityHeadersMiddleware>();
    }
}
