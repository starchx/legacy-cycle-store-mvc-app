using System.ComponentModel.DataAnnotations;

namespace CycleStore.Web.Models.Settings;

/// <summary>
/// Configuration settings for Cross-Origin Resource Sharing (CORS) policies.
/// </summary>
public class CorsSettings
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "Cors";

    /// <summary>
    /// Allowed origins for general web application requests.
    /// Example: ["http://localhost:3000", "https://cyclestore.com"]
    /// </summary>
    public List<string> AllowedOrigins { get; set; } = new();

    /// <summary>
    /// Allowed origins for API requests.
    /// Example: ["http://localhost:3000", "https://app.cyclestore.com"]
    /// </summary>
    public List<string> ApiAllowedOrigins { get; set; } = new();

    /// <summary>
    /// Allowed origins for mobile application requests.
    /// Example: ["capacitor://localhost", "ionic://localhost"]
    /// </summary>
    public List<string> MobileAllowedOrigins { get; set; } = new();

    /// <summary>
    /// Allow credentials (cookies, authorization headers) in CORS requests.
    /// Default: true
    /// </summary>
    public bool AllowCredentials { get; set; } = true;

    /// <summary>
    /// Maximum age in seconds for CORS preflight cache.
    /// Default: 3600 (1 hour)
    /// </summary>
    public int PreflightMaxAgeSeconds { get; set; } = 3600;
}
