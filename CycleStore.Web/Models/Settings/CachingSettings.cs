using System.ComponentModel.DataAnnotations;

namespace CycleStore.Web.Models.Settings;

/// <summary>
/// Configuration settings for caching (Redis, Response, Output, Memory).
/// </summary>
public class CachingSettings
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "Caching";

    /// <summary>
    /// Response caching configuration.
    /// </summary>
    public ResponseCachingSettings Response { get; set; } = new();

    /// <summary>
    /// Output caching configuration.
    /// </summary>
    public OutputCachingSettings Output { get; set; } = new();

    /// <summary>
    /// Redis distributed caching configuration.
    /// </summary>
    public RedisCachingSettings Redis { get; set; } = new();

    /// <summary>
    /// In-memory caching configuration.
    /// </summary>
    public MemoryCachingSettings Memory { get; set; } = new();
}

/// <summary>
/// Response caching settings for HTTP response caching middleware.
/// </summary>
public class ResponseCachingSettings
{
    /// <summary>
    /// Maximum size in bytes for cached response bodies.
    /// Default: 1048576 (1 MB)
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "MaximumBodySize must be non-negative")]
    public long MaximumBodySize { get; set; } = 1048576;

    /// <summary>
    /// Maximum total size in bytes for the response cache.
    /// Default: 104857600 (100 MB)
    /// </summary>
    [Range(0, long.MaxValue, ErrorMessage = "SizeLimit must be non-negative")]
    public long SizeLimit { get; set; } = 104857600;
}

/// <summary>
/// Output caching settings for endpoint-level caching.
/// </summary>
public class OutputCachingSettings
{
    /// <summary>
    /// Default cache expiration time in minutes.
    /// Default: 5
    /// </summary>
    [Range(1, 1440, ErrorMessage = "DefaultExpirationMinutes must be between 1 and 1440")]
    public int DefaultExpirationMinutes { get; set; } = 5;

    /// <summary>
    /// Cache expiration time for product data in minutes.
    /// Default: 10
    /// </summary>
    public int ProductsExpirationMinutes { get; set; } = 10;

    /// <summary>
    /// Cache expiration time for category data in minutes.
    /// Default: 30
    /// </summary>
    public int CategoriesExpirationMinutes { get; set; } = 30;

    /// <summary>
    /// Cache expiration time for static content in hours.
    /// Default: 24
    /// </summary>
    public int StaticExpirationHours { get; set; } = 24;
}

/// <summary>
/// Redis distributed caching settings.
/// </summary>
public class RedisCachingSettings
{
    /// <summary>
    /// Redis instance name prefix for all cache keys.
    /// Default: "CycleStore:"
    /// </summary>
    public string InstanceName { get; set; } = "CycleStore:";

    /// <summary>
    /// Connection timeout in milliseconds.
    /// Default: 5000
    /// </summary>
    [Range(100, 60000, ErrorMessage = "ConnectTimeoutMs must be between 100 and 60000")]
    public int ConnectTimeoutMs { get; set; } = 5000;

    /// <summary>
    /// Synchronous operation timeout in milliseconds.
    /// Default: 5000
    /// </summary>
    [Range(100, 60000, ErrorMessage = "SyncTimeoutMs must be between 100 and 60000")]
    public int SyncTimeoutMs { get; set; } = 5000;

    /// <summary>
    /// Enable Redis connection retry on failure.
    /// Default: true
    /// </summary>
    public bool RetryOnFailure { get; set; } = true;
}

/// <summary>
/// In-memory caching settings (fallback when Redis is unavailable).
/// </summary>
public class MemoryCachingSettings
{
    /// <summary>
    /// Maximum size in bytes for the memory cache.
    /// Default: 104857600 (100 MB)
    /// </summary>
    [Range(1048576, long.MaxValue, ErrorMessage = "SizeLimit must be at least 1 MB")]
    public long SizeLimit { get; set; } = 104857600;

    /// <summary>
    /// Percentage of cache to compact when size limit is exceeded (0.0 to 1.0).
    /// Default: 0.25 (25%)
    /// </summary>
    [Range(0.0, 1.0, ErrorMessage = "CompactionPercentage must be between 0 and 1")]
    public double CompactionPercentage { get; set; } = 0.25;

    /// <summary>
    /// Frequency in minutes to scan for expired items.
    /// Default: 5
    /// </summary>
    [Range(1, 60, ErrorMessage = "ExpirationScanFrequencyMinutes must be between 1 and 60")]
    public int ExpirationScanFrequencyMinutes { get; set; } = 5;
}
