using System.ComponentModel.DataAnnotations;

namespace CycleStore.Web.Models.Settings;

/// <summary>
/// Configuration settings for audit logging of sensitive operations.
/// </summary>
public class AuditLoggingSettings
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "AuditLogging";

    /// <summary>
    /// Enable audit logging for sensitive operations.
    /// Default: true
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// List of endpoint paths that require audit logging.
    /// Example: ["/api/products", "/api/customers", "/api/orders"]
    /// </summary>
    public List<string> SensitiveEndpoints { get; set; } = new();

    /// <summary>
    /// Log request body for audit trail (be careful with sensitive data).
    /// Default: false
    /// </summary>
    public bool LogRequestBody { get; set; } = false;

    /// <summary>
    /// Log response body for audit trail.
    /// Default: false
    /// </summary>
    public bool LogResponseBody { get; set; } = false;

    /// <summary>
    /// Maximum body size in bytes to log (prevents logging large payloads).
    /// Default: 4096 (4 KB)
    /// </summary>
    [Range(0, 1048576, ErrorMessage = "MaxBodySizeBytes must be between 0 and 1048576 (1 MB)")]
    public int MaxBodySizeBytes { get; set; } = 4096;
}
