using StackExchange.Redis;

namespace CycleStore.Web.Configuration;

/// <summary>
/// Configuration for distributed caching with Redis and response caching
/// </summary>
public static class CachingConfiguration
{
    /// <summary>
    /// Configures distributed caching with Redis and in-memory fallback
    /// </summary>
    public static IServiceCollection ConfigureCaching(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Add response caching
        services.AddResponseCaching(options =>
        {
            options.MaximumBodySize = configuration.GetValue<long>("Caching:Response:MaximumBodySize", 1024 * 1024); // 1 MB default
            options.UseCaseSensitivePaths = false;
            options.SizeLimit = configuration.GetValue<long>("Caching:Response:SizeLimit", 100 * 1024 * 1024); // 100 MB default
        });

        // Add output caching for ASP.NET Core 7+
        services.AddOutputCache(options =>
        {
            // Default cache policy
            options.AddBasePolicy(builder => builder
                .Expire(TimeSpan.FromMinutes(configuration.GetValue<int>("Caching:Output:DefaultExpirationMinutes", 5))));

            // Cache policy for product listings
            options.AddPolicy("Products", builder => builder
                .Expire(TimeSpan.FromMinutes(configuration.GetValue<int>("Caching:Output:ProductsExpirationMinutes", 10)))
                .Tag("products"));

            // Cache policy for categories
            options.AddPolicy("Categories", builder => builder
                .Expire(TimeSpan.FromMinutes(configuration.GetValue<int>("Caching:Output:CategoriesExpirationMinutes", 30)))
                .Tag("categories"));

            // Cache policy for static content
            options.AddPolicy("Static", builder => builder
                .Expire(TimeSpan.FromHours(configuration.GetValue<int>("Caching:Output:StaticExpirationHours", 24)))
                .Tag("static"));
        });

        // Configure Redis distributed cache
        var redisConnection = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrEmpty(redisConnection))
        {
            try
            {
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnection;
                    options.InstanceName = configuration.GetValue<string>("Caching:Redis:InstanceName", "CycleStore:");
                    options.ConfigurationOptions = ConfigurationOptions.Parse(redisConnection);
                    options.ConfigurationOptions.AbortOnConnectFail = false;
                    options.ConfigurationOptions.ConnectTimeout = configuration.GetValue<int>("Caching:Redis:ConnectTimeoutMs", 5000);
                    options.ConfigurationOptions.SyncTimeout = configuration.GetValue<int>("Caching:Redis:SyncTimeoutMs", 5000);
                });

                // Register Redis connection multiplexer for advanced scenarios
                services.AddSingleton<IConnectionMultiplexer>(sp =>
                {
                    var configOptions = ConfigurationOptions.Parse(redisConnection);
                    configOptions.AbortOnConnectFail = false;
                    return ConnectionMultiplexer.Connect(configOptions);
                });
            }
            catch (Exception)
            {
                // Fall back to memory cache if Redis is not available
                services.AddDistributedMemoryCache();
            }
        }
        else
        {
            // Use in-memory distributed cache as fallback
            services.AddDistributedMemoryCache();
        }

        // Add memory cache
        services.AddMemoryCache(options =>
        {
            options.SizeLimit = configuration.GetValue<long>("Caching:Memory:SizeLimit", 1024 * 1024 * 100); // 100 MB
            options.CompactionPercentage = configuration.GetValue<double>("Caching:Memory:CompactionPercentage", 0.25);
            options.ExpirationScanFrequency = TimeSpan.FromMinutes(
                configuration.GetValue<int>("Caching:Memory:ExpirationScanFrequencyMinutes", 5));
        });

        return services;
    }
}
