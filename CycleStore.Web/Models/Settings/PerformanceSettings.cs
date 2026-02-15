using System.ComponentModel.DataAnnotations;

namespace CycleStore.Web.Models.Settings;

/// <summary>
/// Configuration settings for performance monitoring and optimization.
/// </summary>
public class PerformanceSettings
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "Performance";

    /// <summary>
    /// Threshold in milliseconds for logging slow requests.
    /// Requests exceeding this duration will be logged as warnings.
    /// Default: 1000 (1 second)
    /// </summary>
    [Range(100, 60000, ErrorMessage = "SlowRequestThresholdMs must be between 100 and 60000")]
    public int SlowRequestThresholdMs { get; set; } = 1000;

    /// <summary>
    /// Enable performance profiling and detailed metrics.
    /// Default: false (enable in Development only)
    /// </summary>
    public bool EnableProfiling { get; set; } = false;

    /// <summary>
    /// Enable response compression for API responses.
    /// Default: true
    /// </summary>
    public bool EnableCompression { get; set; } = true;

    /// <summary>
    /// Minimum response size in bytes to trigger compression.
    /// Default: 4096 (4 KB)
    /// </summary>
    public int CompressionMinimumBytes { get; set; } = 4096;
}
