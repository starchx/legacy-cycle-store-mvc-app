using System.ComponentModel.DataAnnotations;

namespace CycleStore.Web.Models.Settings;

/// <summary>
/// Configuration settings for database connections and behavior.
/// </summary>
public class DatabaseSettings
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "ConnectionStrings";

    /// <summary>
    /// Primary database connection string for SQL Server.
    /// Example: "Server=localhost;Database=CYCLE_STORE;Integrated Security=true;TrustServerCertificate=true"
    /// </summary>
    [Required(ErrorMessage = "DefaultConnection is required")]
    public string DefaultConnection { get; set; } = string.Empty;

    /// <summary>
    /// Redis cache connection string.
    /// Example: "localhost:6379,password=mypassword,ssl=False,abortConnect=False"
    /// Leave empty to use in-memory caching instead of Redis.
    /// </summary>
    public string? Redis { get; set; }

    /// <summary>
    /// Maximum number of retry attempts for transient database failures.
    /// Default: 3
    /// </summary>
    public int MaxRetryCount { get; set; } = 3;

    /// <summary>
    /// Maximum delay in seconds between retries.
    /// Default: 30
    /// </summary>
    public int MaxRetryDelay { get; set; } = 30;

    /// <summary>
    /// Command timeout in seconds for database operations.
    /// Default: 30
    /// </summary>
    public int CommandTimeout { get; set; } = 30;

    /// <summary>
    /// Enable sensitive data logging for Entity Framework (Development only).
    /// Default: false
    /// </summary>
    public bool EnableSensitiveDataLogging { get; set; } = false;

    /// <summary>
    /// Enable detailed error messages for Entity Framework (Development only).
    /// Default: false
    /// </summary>
    public bool EnableDetailedErrors { get; set; } = false;
}
