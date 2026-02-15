using System.ComponentModel.DataAnnotations;

namespace CycleStore.Web.Models.Settings;

/// <summary>
/// Configuration settings for API versioning strategy.
/// </summary>
public class ApiVersioningSettings
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "ApiVersioning";

    /// <summary>
    /// API versioning method: "UrlSegment", "QueryString", "Header", or "MediaType"
    /// Default: "UrlSegment" (e.g., /api/v1/products)
    /// </summary>
    [Required(ErrorMessage = "ApiVersioning Method is required")]
    public string Method { get; set; } = "UrlSegment";

    /// <summary>
    /// Default API version when not specified in the request.
    /// Default: "1.0"
    /// </summary>
    public string DefaultVersion { get; set; } = "1.0";

    /// <summary>
    /// Assume default version when not specified.
    /// Default: true
    /// </summary>
    public bool AssumeDefaultVersionWhenUnspecified { get; set; } = true;

    /// <summary>
    /// Report API versions in response headers.
    /// Default: true
    /// </summary>
    public bool ReportApiVersions { get; set; } = true;
}
