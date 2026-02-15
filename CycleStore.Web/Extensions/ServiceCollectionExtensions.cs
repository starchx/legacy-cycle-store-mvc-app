using CycleStore.Web.Filters;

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

        // Add Response Compression
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
        });

        return services;
    }
}
