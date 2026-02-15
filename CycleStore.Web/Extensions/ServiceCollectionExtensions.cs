using CycleStore.Web.Filters;
using CycleStore.Web.Services.Security;

namespace CycleStore.Web.Extensions;

/// <summary>
/// Extension methods for IServiceCollection to register Web layer services
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Add Web-specific services
    /// </summary>
    public static IServiceCollection AddWebServices(this IServiceCollection services)
    {
        // Register filters
        services.AddScoped<ApiExceptionFilterAttribute>();

        // Add MVC options
        services.AddControllers(options =>
        {
            // Add global exception filter
            options.Filters.Add<ApiExceptionFilterAttribute>();
        });

        // Add HTTP Context Accessor
        services.AddHttpContextAccessor();

        // Add Memory Cache
        services.AddMemoryCache();

        // Add Response Compression with Brotli and GZip
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProvider>();
            options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();
            options.MimeTypes = Microsoft.AspNetCore.ResponseCompression.ResponseCompressionDefaults.MimeTypes.Concat(new[]
            {
                "application/json",
                "application/javascript",
                "text/json",
                "text/css",
                "text/html",
                "text/plain",
                "image/svg+xml"
            });
        });

        // Configure Brotli compression level
        services.Configure<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProviderOptions>(options =>
        {
            options.Level = System.IO.Compression.CompressionLevel.Fastest;
        });

        // Configure GZip compression level
        services.Configure<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProviderOptions>(options =>
        {
            options.Level = System.IO.Compression.CompressionLevel.Fastest;
        });

        return services;
    }

    /// <summary>
    /// Add security services
    /// </summary>
    public static IServiceCollection AddSecurityServices(this IServiceCollection services)
    {
        // Register JWT token service
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        // Register API key service
        services.AddScoped<IApiKeyService, ApiKeyService>();

        // Register input sanitization service
        services.AddScoped<IInputSanitizationService, InputSanitizationService>();

        // Register data protection service
        services.AddScoped<IDataProtectionService, DataProtectionService>();

        // Add anti-forgery services
        services.AddAntiforgery(options =>
        {
            options.HeaderName = "X-CSRF-TOKEN";
            options.Cookie.Name = "CycleStore.AntiForgery";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
        });

        return services;
    }
}
