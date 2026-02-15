using CycleStore.Application.Common.Interfaces;
using CycleStore.Domain.Interfaces;
using CycleStore.Infrastructure.Caching;
using CycleStore.Infrastructure.Data;
using CycleStore.Infrastructure.Data.Interceptors;
using CycleStore.Infrastructure.Data.Repositories;
using CycleStore.Infrastructure.Monitoring;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CycleStore.Infrastructure;

/// <summary>
/// Extension methods for configuring infrastructure services in the dependency injection container.
/// This class follows the Clean Architecture pattern by providing a single entry point
/// for registering all infrastructure dependencies.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services to the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register interceptors
        services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        services.AddScoped<AuditableEntityInterceptor>();

        // Get connection string from configuration
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        // Get database configuration options
        var maxRetryCount = configuration.GetValue<int>("Database:MaxRetryCount", 3);
        var maxRetryDelay = configuration.GetValue<int>("Database:MaxRetryDelay", 30);
        var commandTimeout = configuration.GetValue<int>("Database:CommandTimeout", 30);
        var enableSensitiveDataLogging = configuration.GetValue<bool>("Database:EnableSensitiveDataLogging", false);
        var enableDetailedErrors = configuration.GetValue<bool>("Database:EnableDetailedErrors", false);

        // Register DbContext with SQL Server
        services.AddDbContext<CycleStoreDbContext>((serviceProvider, options) =>
        {
            // Add interceptors
            var interceptor = serviceProvider.GetRequiredService<AuditableEntityInterceptor>();

            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(CycleStoreDbContext).Assembly.FullName);

                    // Configure connection resilience (retry policy for transient failures)
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: maxRetryCount,
                        maxRetryDelay: TimeSpan.FromSeconds(maxRetryDelay),
                        errorNumbersToAdd: null);

                    // Set command timeout
                    sqlOptions.CommandTimeout(commandTimeout);
                });

            // Add the interceptor
            options.AddInterceptors(interceptor);

            // Configure logging and diagnostics
            if (enableSensitiveDataLogging)
            {
                options.EnableSensitiveDataLogging();
            }

            if (enableDetailedErrors)
            {
                options.EnableDetailedErrors();
            }
        });

        // Register the DbContext interface
        services.AddScoped<ICycleStoreDbContext>(provider => provider.GetRequiredService<CycleStoreDbContext>());
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<CycleStoreDbContext>());

        // Register repositories
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        // Register caching services
        services.AddSingleton<ICacheService, CacheService>();

        // Register monitoring and metrics services
        services.AddScoped<IMetricsService, MetricsService>();
        services.AddScoped<BusinessMetricsService>();

        // Register custom health checks
        services.AddHealthChecks()
            .AddDbContextCheck<CycleStoreDbContext>(
                name: "database",
                tags: new[] { "db", "sql", "sqlserver", "ready" })
            .AddCheck<DatabaseHealthCheck>(
                name: "database-detailed",
                tags: new[] { "db", "sql", "ready" })
            .AddCheck<DatabaseSchemaVersionHealthCheck>(
                name: "database-schema-version",
                tags: new[] { "db", "schema", "ready" });

        return services;
    }

    /// <summary>
    /// Adds infrastructure services with connection string options pattern.
    /// This overload allows for more advanced configuration scenarios.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="connectionString">The database connection string.</param>
    /// <param name="configureOptions">Optional action to configure additional DbContext options.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        Action<DbContextOptionsBuilder>? configureOptions = null)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));

        // Register interceptors
        services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        services.AddScoped<AuditableEntityInterceptor>();

        // Register DbContext with SQL Server
        services.AddDbContext<CycleStoreDbContext>((serviceProvider, options) =>
        {
            var interceptor = serviceProvider.GetRequiredService<AuditableEntityInterceptor>();

            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(CycleStoreDbContext).Assembly.FullName);
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                    sqlOptions.CommandTimeout(30);
                });

            options.AddInterceptors(interceptor);

            // Apply additional configuration if provided
            configureOptions?.Invoke(options);
        });

        // Register the DbContext interface
        services.AddScoped<ICycleStoreDbContext>(provider => provider.GetRequiredService<CycleStoreDbContext>());
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<CycleStoreDbContext>());

        // Register repositories
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        // Register caching services
        services.AddSingleton<ICacheService, CacheService>();

        // Add health checks
        services.AddHealthChecks()
            .AddDbContextCheck<CycleStoreDbContext>(
                name: "database",
                tags: new[] { "db", "sql", "sqlserver" });

        return services;
    }
}
