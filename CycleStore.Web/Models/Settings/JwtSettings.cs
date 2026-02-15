using System.ComponentModel.DataAnnotations;

namespace CycleStore.Web.Models.Settings;

/// <summary>
/// Configuration settings for JWT authentication and token generation.
/// </summary>
public class JwtSettings
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "JwtSettings";

    /// <summary>
    /// Secret key used for signing JWT tokens.
    /// Must be at least 32 characters long for security.
    /// IMPORTANT: Store in user secrets (development) or Azure Key Vault (production).
    /// </summary>
    [Required(ErrorMessage = "JWT SecretKey is required")]
    [MinLength(32, ErrorMessage = "JWT SecretKey must be at least 32 characters long")]
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    /// Token issuer identifier (typically the API name/URL).
    /// Example: "CycleStore.Api" or "https://api.cyclestore.com"
    /// </summary>
    [Required(ErrorMessage = "JWT Issuer is required")]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// Token audience identifier (typically the client application name/URL).
    /// Example: "CycleStore.Client" or "https://cyclestore.com"
    /// </summary>
    [Required(ErrorMessage = "JWT Audience is required")]
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Access token expiration time in minutes.
    /// Recommended: 15-60 minutes for production, longer for development.
    /// Default: 60
    /// </summary>
    [Range(5, 1440, ErrorMessage = "ExpirationMinutes must be between 5 and 1440 (24 hours)")]
    public int ExpirationMinutes { get; set; } = 60;

    /// <summary>
    /// Refresh token expiration time in days.
    /// Recommended: 7-30 days.
    /// Default: 7
    /// </summary>
    [Range(1, 365, ErrorMessage = "RefreshTokenExpirationDays must be between 1 and 365")]
    public int RefreshTokenExpirationDays { get; set; } = 7;

    /// <summary>
    /// Allow clock skew in seconds to account for time differences between servers.
    /// Default: 300 (5 minutes)
    /// </summary>
    public int ClockSkewSeconds { get; set; } = 300;

    /// <summary>
    /// Require HTTPS for token transmission (should be true in production).
    /// Default: true
    /// </summary>
    public bool RequireHttps { get; set; } = true;

    /// <summary>
    /// Validate token lifetime during authentication.
    /// Default: true
    /// </summary>
    public bool ValidateLifetime { get; set; } = true;

    /// <summary>
    /// Validate token issuer during authentication.
    /// Default: true
    /// </summary>
    public bool ValidateIssuer { get; set; } = true;

    /// <summary>
    /// Validate token audience during authentication.
    /// Default: true
    /// </summary>
    public bool ValidateAudience { get; set; } = true;
}
