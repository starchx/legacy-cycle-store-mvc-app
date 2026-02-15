using System.ComponentModel.DataAnnotations;

namespace CycleStore.Web.Models.Settings;

/// <summary>
/// General application configuration settings.
/// </summary>
public class ApplicationSettings
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "Application";

    /// <summary>
    /// Application name displayed in logs and API documentation.
    /// Default: "CycleStore API"
    /// </summary>
    [Required(ErrorMessage = "Application Name is required")]
    public string Name { get; set; } = "CycleStore API";

    /// <summary>
    /// Application version following semantic versioning (major.minor.patch).
    /// Example: "1.0.0"
    /// </summary>
    [Required(ErrorMessage = "Application Version is required")]
    [RegularExpression(@"^\d+\.\d+\.\d+$", ErrorMessage = "Version must follow semantic versioning (e.g., 1.0.0)")]
    public string Version { get; set; } = "1.0.0";

    /// <summary>
    /// Current environment name (Development, Staging, Production).
    /// </summary>
    [Required(ErrorMessage = "Application Environment is required")]
    public string Environment { get; set; } = "Production";

    /// <summary>
    /// Application description for API documentation.
    /// </summary>
    public string Description { get; set; } = "CycleStore - Bicycle E-Commerce Platform";

    /// <summary>
    /// Contact email for support and inquiries.
    /// </summary>
    [EmailAddress(ErrorMessage = "Invalid contact email address")]
    public string? ContactEmail { get; set; }

    /// <summary>
    /// Base URL for the application (used for link generation).
    /// Example: "https://cyclestore.com"
    /// </summary>
    [Url(ErrorMessage = "Invalid base URL")]
    public string? BaseUrl { get; set; }

    /// <summary>
    /// Enable detailed error messages in API responses (Development only).
    /// Default: false
    /// </summary>
    public bool ShowDetailedErrors { get; set; } = false;

    /// <summary>
    /// Enable API documentation (Swagger/OpenAPI).
    /// Default: true
    /// </summary>
    public bool EnableApiDocumentation { get; set; } = true;

    /// <summary>
    /// Enable health check endpoints.
    /// Default: true
    /// </summary>
    public bool EnableHealthChecks { get; set; } = true;
}
