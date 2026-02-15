using System.Text;
using System.Text.Json;

namespace CycleStore.Web.Middleware;

/// <summary>
/// Middleware for auditing sensitive operations (CREATE, UPDATE, DELETE)
/// </summary>
public class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditLoggingMiddleware> _logger;
    private readonly HashSet<string> _sensitiveEndpoints;
    private readonly bool _isEnabled;

    public AuditLoggingMiddleware(
        RequestDelegate next,
        ILogger<AuditLoggingMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _isEnabled = configuration.GetValue<bool>("AuditLogging:Enabled", true);

        // Load sensitive endpoints from configuration
        var endpoints = configuration.GetSection("AuditLogging:SensitiveEndpoints").Get<string[]>()
            ?? new[] { "/api/products", "/api/categories", "/api/orders", "/api/customers", "/api/users" };

        _sensitiveEndpoints = new HashSet<string>(endpoints, StringComparer.OrdinalIgnoreCase);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!_isEnabled || !ShouldAudit(context))
        {
            await _next(context);
            return;
        }

        // Capture request details before processing
        var auditInfo = await CaptureRequestInfoAsync(context);

        // Capture original response body stream
        var originalBodyStream = context.Response.Body;

        try
        {
            // Replace response stream to capture response
            using var responseBodyStream = new MemoryStream();
            context.Response.Body = responseBodyStream;

            // Process the request
            await _next(context);

            // Capture response details
            auditInfo.ResponseStatusCode = context.Response.StatusCode;
            auditInfo.ResponseCompletedAt = DateTime.UtcNow;

            // Log audit information
            LogAuditEntry(auditInfo);

            // Copy captured response back to original stream
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            await responseBodyStream.CopyToAsync(originalBodyStream);
        }
        finally
        {
            // Restore original response stream
            context.Response.Body = originalBodyStream;
        }
    }

    private bool ShouldAudit(HttpContext context)
    {
        // Only audit modifying operations
        if (context.Request.Method != "POST" &&
            context.Request.Method != "PUT" &&
            context.Request.Method != "DELETE" &&
            context.Request.Method != "PATCH")
        {
            return false;
        }

        // Check if endpoint is in sensitive list
        var path = context.Request.Path.Value ?? string.Empty;
        return _sensitiveEndpoints.Any(endpoint => path.StartsWith(endpoint, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<AuditInfo> CaptureRequestInfoAsync(HttpContext context)
    {
        var auditInfo = new AuditInfo
        {
            RequestId = context.Items.TryGetValue("CorrelationId", out var correlationId)
                ? correlationId?.ToString() ?? Guid.NewGuid().ToString()
                : Guid.NewGuid().ToString(),
            Timestamp = DateTime.UtcNow,
            UserId = context.User?.Identity?.Name ?? "Anonymous",
            UserEmail = context.User?.Claims?.FirstOrDefault(c => c.Type == "email")?.Value,
            IpAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            Method = context.Request.Method,
            Path = context.Request.Path.Value ?? string.Empty,
            QueryString = context.Request.QueryString.Value ?? string.Empty,
            UserAgent = context.Request.Headers["User-Agent"].ToString()
        };

        // Capture request body for POST/PUT/PATCH (be careful with large payloads)
        if ((context.Request.Method == "POST" || context.Request.Method == "PUT" || context.Request.Method == "PATCH") &&
            context.Request.ContentLength.HasValue &&
            context.Request.ContentLength < 10 * 1024) // Only capture bodies < 10KB
        {
            context.Request.EnableBuffering();
            context.Request.Body.Position = 0;

            using var reader = new StreamReader(
                context.Request.Body,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024,
                leaveOpen: true);

            auditInfo.RequestBody = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
        }

        return auditInfo;
    }

    private void LogAuditEntry(AuditInfo auditInfo)
    {
        var duration = auditInfo.ResponseCompletedAt - auditInfo.Timestamp;

        var auditLogEntry = new
        {
            AuditType = "SensitiveOperation",
            auditInfo.RequestId,
            auditInfo.Timestamp,
            auditInfo.UserId,
            auditInfo.UserEmail,
            auditInfo.IpAddress,
            auditInfo.Method,
            auditInfo.Path,
            auditInfo.QueryString,
            auditInfo.ResponseStatusCode,
            DurationMs = duration.TotalMilliseconds,
            Success = auditInfo.ResponseStatusCode >= 200 && auditInfo.ResponseStatusCode < 300,
            auditInfo.UserAgent
        };

        // Log at appropriate level based on response status
        if (auditInfo.ResponseStatusCode >= 200 && auditInfo.ResponseStatusCode < 300)
        {
            _logger.LogInformation(
                "AUDIT: {Method} {Path} by {UserId} ({UserEmail}) from {IpAddress} - Status: {StatusCode}, Duration: {DurationMs}ms, RequestId: {RequestId}",
                auditInfo.Method,
                auditInfo.Path,
                auditInfo.UserId,
                auditInfo.UserEmail ?? "N/A",
                auditInfo.IpAddress,
                auditInfo.ResponseStatusCode,
                duration.TotalMilliseconds,
                auditInfo.RequestId);
        }
        else
        {
            _logger.LogWarning(
                "AUDIT FAILURE: {Method} {Path} by {UserId} ({UserEmail}) from {IpAddress} - Status: {StatusCode}, Duration: {DurationMs}ms, RequestId: {RequestId}",
                auditInfo.Method,
                auditInfo.Path,
                auditInfo.UserId,
                auditInfo.UserEmail ?? "N/A",
                auditInfo.IpAddress,
                auditInfo.ResponseStatusCode,
                duration.TotalMilliseconds,
                auditInfo.RequestId);
        }

        // In production, consider sending audit logs to a separate audit storage system
        // such as Azure Event Hub, AWS CloudTrail, or a dedicated audit database
    }

    private class AuditInfo
    {
        public string RequestId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public DateTime ResponseCompletedAt { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? UserEmail { get; set; }
        public string IpAddress { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string QueryString { get; set; } = string.Empty;
        public string? RequestBody { get; set; }
        public int ResponseStatusCode { get; set; }
        public string UserAgent { get; set; } = string.Empty;
    }
}
