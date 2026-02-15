using System.ComponentModel.DataAnnotations;

namespace CycleStore.Web.Models.Settings;

/// <summary>
/// Configuration settings for rate limiting policies.
/// </summary>
public class RateLimitingSettings
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "RateLimiting";

    /// <summary>
    /// Global rate limit settings for all endpoints.
    /// </summary>
    public RateLimitPolicy Global { get; set; } = new();

    /// <summary>
    /// Rate limit settings for API endpoints.
    /// </summary>
    public RateLimitPolicy Api { get; set; } = new();

    /// <summary>
    /// Rate limit settings for authentication endpoints.
    /// </summary>
    public RateLimitPolicy Auth { get; set; } = new();

    /// <summary>
    /// Sliding window rate limit settings.
    /// </summary>
    public SlidingWindowPolicy? Sliding { get; set; }

    /// <summary>
    /// Token bucket rate limit settings.
    /// </summary>
    public TokenBucketPolicy? TokenBucket { get; set; }
}

/// <summary>
/// Fixed window rate limit policy configuration.
/// </summary>
public class RateLimitPolicy
{
    /// <summary>
    /// Maximum number of requests allowed in the time window.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "PermitLimit must be at least 1")]
    public int PermitLimit { get; set; } = 100;

    /// <summary>
    /// Time window duration in minutes.
    /// </summary>
    [Range(1, 1440, ErrorMessage = "WindowMinutes must be between 1 and 1440 (24 hours)")]
    public int WindowMinutes { get; set; } = 1;

    /// <summary>
    /// Number of requests that can queue when limit is exceeded.
    /// Default: 0 (no queueing)
    /// </summary>
    public int QueueLimit { get; set; } = 0;
}

/// <summary>
/// Sliding window rate limit policy configuration.
/// </summary>
public class SlidingWindowPolicy
{
    /// <summary>
    /// Maximum number of requests allowed in the time window.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "PermitLimit must be at least 1")]
    public int PermitLimit { get; set; } = 50;

    /// <summary>
    /// Time window duration in seconds.
    /// </summary>
    [Range(1, 3600, ErrorMessage = "WindowSeconds must be between 1 and 3600")]
    public int WindowSeconds { get; set; } = 30;

    /// <summary>
    /// Number of segments to divide the window into.
    /// Default: 8
    /// </summary>
    public int SegmentsPerWindow { get; set; } = 8;
}

/// <summary>
/// Token bucket rate limit policy configuration.
/// </summary>
public class TokenBucketPolicy
{
    /// <summary>
    /// Maximum number of tokens in the bucket.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "TokenLimit must be at least 1")]
    public int TokenLimit { get; set; } = 100;

    /// <summary>
    /// Time period in seconds for token replenishment.
    /// </summary>
    [Range(1, 3600, ErrorMessage = "ReplenishmentSeconds must be between 1 and 3600")]
    public int ReplenishmentSeconds { get; set; } = 10;

    /// <summary>
    /// Number of tokens to add per replenishment period.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "TokensPerPeriod must be at least 1")]
    public int TokensPerPeriod { get; set; } = 20;
}
