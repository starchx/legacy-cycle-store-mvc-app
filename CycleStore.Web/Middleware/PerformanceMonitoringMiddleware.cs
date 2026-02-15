using System.Diagnostics;

namespace CycleStore.Web.Middleware;

/// <summary>
/// Middleware for monitoring performance and logging slow requests (>1000ms)
/// </summary>
public class PerformanceMonitoringMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceMonitoringMiddleware> _logger;
    private readonly int _slowRequestThresholdMs;

    public PerformanceMonitoringMiddleware(
        RequestDelegate next,
        ILogger<PerformanceMonitoringMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _slowRequestThresholdMs = configuration.GetValue<int>("Performance:SlowRequestThresholdMs", 1000);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            // Log slow requests
            if (stopwatch.ElapsedMilliseconds > _slowRequestThresholdMs)
            {
                var correlationId = context.Items.TryGetValue("CorrelationId", out var id) ? id : "N/A";

                _logger.LogWarning(
                    "SLOW REQUEST: {Method} {Path} took {ElapsedMilliseconds}ms (threshold: {Threshold}ms). " +
                    "StatusCode: {StatusCode}, CorrelationId: {CorrelationId}, UserAgent: {UserAgent}",
                    context.Request.Method,
                    context.Request.Path,
                    stopwatch.ElapsedMilliseconds,
                    _slowRequestThresholdMs,
                    context.Response.StatusCode,
                    correlationId,
                    context.Request.Headers["User-Agent"].ToString()
                );

                // Add performance warning to response headers
                context.Response.Headers["X-Performance-Warning"] =
                    $"Request took {stopwatch.ElapsedMilliseconds}ms";
            }

            // Add performance metrics to response headers for all requests
            context.Response.Headers["X-Response-Time-Ms"] =
                stopwatch.ElapsedMilliseconds.ToString();
        }
    }
}
