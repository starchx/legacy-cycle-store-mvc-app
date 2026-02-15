using Serilog.Context;
using System.Diagnostics;

namespace CycleStore.Web.Middleware;

/// <summary>
/// Middleware for logging HTTP requests and responses with correlation IDs for distributed tracing
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Generate or retrieve correlation ID
        var correlationId = GetOrCreateCorrelationId(context);

        // Store correlation ID in HttpContext for use by other middleware
        context.Items["CorrelationId"] = correlationId;

        // Add correlation ID to response headers for client-side tracing
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Correlation-ID"] = correlationId;
            return Task.CompletedTask;
        });

        // Use Serilog's LogContext to enrich all logs with correlation ID
        using (LogContext.PushProperty("CorrelationId", correlationId))
        using (LogContext.PushProperty("RequestPath", context.Request.Path))
        using (LogContext.PushProperty("RequestMethod", context.Request.Method))
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Log incoming request
                _logger.LogInformation(
                    "HTTP {Method} {Path} started. CorrelationId: {CorrelationId}, UserAgent: {UserAgent}, RemoteIP: {RemoteIP}",
                    context.Request.Method,
                    context.Request.Path,
                    correlationId,
                    context.Request.Headers["User-Agent"].ToString(),
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown"
                );

                // Call the next middleware in the pipeline
                await _next(context);

                stopwatch.Stop();

                // Log completed request
                _logger.LogInformation(
                    "HTTP {Method} {Path} completed with status {StatusCode} in {ElapsedMilliseconds}ms. CorrelationId: {CorrelationId}",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds,
                    correlationId
                );
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                // Log failed request
                _logger.LogError(
                    ex,
                    "HTTP {Method} {Path} failed after {ElapsedMilliseconds}ms. CorrelationId: {CorrelationId}",
                    context.Request.Method,
                    context.Request.Path,
                    stopwatch.ElapsedMilliseconds,
                    correlationId
                );

                throw;
            }
        }
    }

    /// <summary>
    /// Gets existing correlation ID from request header or creates a new one
    /// </summary>
    private static string GetOrCreateCorrelationId(HttpContext context)
    {
        // Check if correlation ID exists in request headers (from upstream services)
        if (context.Request.Headers.TryGetValue("X-Correlation-ID", out var correlationId) &&
            !string.IsNullOrWhiteSpace(correlationId))
        {
            return correlationId.ToString();
        }

        // Generate new correlation ID
        return Guid.NewGuid().ToString();
    }
}
