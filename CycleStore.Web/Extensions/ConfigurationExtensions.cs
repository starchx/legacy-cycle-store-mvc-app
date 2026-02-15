using System.ComponentModel.DataAnnotations;
using CycleStore.Web.Models.Settings;
using Microsoft.Extensions.Options;

namespace CycleStore.Web.Extensions;

/// <summary>
/// Extension methods for configuration registration and validation.
/// </summary>
public static class ConfigurationExtensions
{
    /// <summary>
    /// Register all strongly-typed configuration classes with validation.
    /// </summary>
    public static IServiceCollection AddConfigurationSettings(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database Settings
        services.Configure<DatabaseSettings>(configuration.GetSection(DatabaseSettings.SectionName))
            .AddOptionsWithValidation<DatabaseSettings>(DatabaseSettings.SectionName);

        // JWT Settings
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName))
            .AddOptionsWithValidation<JwtSettings>(JwtSettings.SectionName);

        // Application Settings
        services.Configure<ApplicationSettings>(configuration.GetSection(ApplicationSettings.SectionName))
            .AddOptionsWithValidation<ApplicationSettings>(ApplicationSettings.SectionName);

        // CORS Settings
        services.Configure<CorsSettings>(configuration.GetSection(CorsSettings.SectionName))
            .AddOptionsWithValidation<CorsSettings>(CorsSettings.SectionName);

        // Rate Limiting Settings
        services.Configure<RateLimitingSettings>(configuration.GetSection(RateLimitingSettings.SectionName))
            .AddOptionsWithValidation<RateLimitingSettings>(RateLimitingSettings.SectionName);

        // Caching Settings
        services.Configure<CachingSettings>(configuration.GetSection(CachingSettings.SectionName))
            .AddOptionsWithValidation<CachingSettings>(CachingSettings.SectionName);

        // Performance Settings
        services.Configure<PerformanceSettings>(configuration.GetSection(PerformanceSettings.SectionName))
            .AddOptionsWithValidation<PerformanceSettings>(PerformanceSettings.SectionName);

        // Audit Logging Settings
        services.Configure<AuditLoggingSettings>(configuration.GetSection(AuditLoggingSettings.SectionName))
            .AddOptionsWithValidation<AuditLoggingSettings>(AuditLoggingSettings.SectionName);

        // API Versioning Settings
        services.Configure<ApiVersioningSettings>(configuration.GetSection(ApiVersioningSettings.SectionName))
            .AddOptionsWithValidation<ApiVersioningSettings>(ApiVersioningSettings.SectionName);

        // Database Settings (from Database section, not ConnectionStrings)
        services.Configure<DatabaseSettings>(options =>
        {
            var dbSection = configuration.GetSection("Database");
            if (dbSection.Exists())
            {
                dbSection.Bind(options);
            }

            // Bind connection strings separately
            var connStrings = configuration.GetSection("ConnectionStrings");
            options.DefaultConnection = connStrings["DefaultConnection"] ?? string.Empty;
            options.Redis = connStrings["Redis"];
        });

        return services;
    }

    /// <summary>
    /// Add options with data annotation validation.
    /// </summary>
    private static IServiceCollection AddOptionsWithValidation<TOptions>(
        this IServiceCollection services,
        string sectionName) where TOptions : class
    {
        services.AddSingleton<IValidateOptions<TOptions>>(
            provider => new DataAnnotationValidateOptions<TOptions>(sectionName));

        return services;
    }

    /// <summary>
    /// Validate all registered configuration settings on application startup.
    /// </summary>
    public static IServiceProvider ValidateConfigurationSettings(this IServiceProvider serviceProvider)
    {
        // Validate each settings class
        ValidateSettings<DatabaseSettings>(serviceProvider);
        ValidateSettings<JwtSettings>(serviceProvider);
        ValidateSettings<ApplicationSettings>(serviceProvider);
        ValidateSettings<CorsSettings>(serviceProvider);
        ValidateSettings<RateLimitingSettings>(serviceProvider);
        ValidateSettings<CachingSettings>(serviceProvider);
        ValidateSettings<PerformanceSettings>(serviceProvider);
        ValidateSettings<AuditLoggingSettings>(serviceProvider);
        ValidateSettings<ApiVersioningSettings>(serviceProvider);

        return serviceProvider;
    }

    /// <summary>
    /// Validate a specific settings class.
    /// </summary>
    private static void ValidateSettings<TSettings>(IServiceProvider serviceProvider) where TSettings : class
    {
        try
        {
            var settings = serviceProvider.GetRequiredService<IOptions<TSettings>>().Value;

            // This will throw if validation fails
            var validationContext = new ValidationContext(settings);
            Validator.ValidateObject(settings, validationContext, validateAllProperties: true);
        }
        catch (OptionsValidationException ex)
        {
            throw new InvalidOperationException(
                $"Configuration validation failed for {typeof(TSettings).Name}: {ex.Message}", ex);
        }
        catch (ValidationException ex)
        {
            throw new InvalidOperationException(
                $"Configuration validation failed for {typeof(TSettings).Name}: {ex.Message}", ex);
        }
    }
}

/// <summary>
/// Validates options using data annotations.
/// </summary>
/// <typeparam name="TOptions">The options type to validate</typeparam>
public class DataAnnotationValidateOptions<TOptions> : IValidateOptions<TOptions> where TOptions : class
{
    private readonly string _name;

    public DataAnnotationValidateOptions(string name)
    {
        _name = name;
    }

    public ValidateOptionsResult Validate(string? name, TOptions options)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(options);

        if (!Validator.TryValidateObject(options, validationContext, validationResults, validateAllProperties: true))
        {
            var errors = validationResults
                .Select(r => $"{_name}: {r.ErrorMessage}")
                .ToList();

            return ValidateOptionsResult.Fail(errors);
        }

        return ValidateOptionsResult.Success;
    }
}
