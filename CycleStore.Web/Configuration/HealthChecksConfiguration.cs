using CycleStore.Infrastructure.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CycleStore.Web.Configuration;

/// <summary>
/// Configuration for health checks
/// </summary>
public static class HealthChecksConfiguration
{
    /// <summary>
    /// Configures comprehensive health checks for the application
    /// </summary>
    public static IServiceCollection ConfigureHealthChecks(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var healthChecksBuilder = services.AddHealthChecks();

        // Database health check
        healthChecksBuilder.AddDbContextCheck<CycleStoreDbContext>(
            name: "database",
            failureStatus: HealthStatus.Unhealthy,
            tags: new[] { "db", "sql", "sqlserver", "ready" });

        // SQL Server connection health check
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrEmpty(connectionString))
        {
            healthChecksBuilder.AddSqlServer(
                connectionString: connectionString,
                healthQuery: "SELECT 1;",
                name: "sqlserver",
                failureStatus: HealthStatus.Unhealthy,
                tags: new[] { "db", "sql", "sqlserver", "ready" });
        }

        // Memory health check
        healthChecksBuilder.AddCheck(
            "memory",
            () =>
            {
                var allocated = GC.GetTotalMemory(forceFullCollection: false);
                var threshold = 1024L * 1024L * 1024L; // 1 GB

                return allocated < threshold
                    ? HealthCheckResult.Healthy($"Memory usage: {allocated / 1024 / 1024} MB")
                    : HealthCheckResult.Degraded($"Memory usage high: {allocated / 1024 / 1024} MB");
            },
            tags: new[] { "memory", "live" });

        // Disk space health check
        healthChecksBuilder.AddCheck(
            "disk",
            () =>
            {
                var driveInfo = new DriveInfo(Path.GetPathRoot(AppContext.BaseDirectory) ?? "/");
                var availableSpace = driveInfo.AvailableFreeSpace;
                var threshold = 1024L * 1024L * 1024L * 5; // 5 GB

                return availableSpace > threshold
                    ? HealthCheckResult.Healthy($"Available disk space: {availableSpace / 1024 / 1024 / 1024} GB")
                    : HealthCheckResult.Degraded($"Low disk space: {availableSpace / 1024 / 1024 / 1024} GB");
            },
            tags: new[] { "disk", "live" });

        // Redis cache health check (if configured)
        var redisConnection = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrEmpty(redisConnection))
        {
            healthChecksBuilder.AddRedis(
                redisConnectionString: redisConnection,
                name: "redis",
                failureStatus: HealthStatus.Degraded, // Degraded, not unhealthy - app can work without cache
                tags: new[] { "cache", "redis", "ready" });
        }

        // Custom application health check
        healthChecksBuilder.AddCheck<ApplicationHealthCheck>(
            "application",
            failureStatus: HealthStatus.Unhealthy,
            tags: new[] { "application", "ready" });

        // Add health checks UI (optional)
        services.AddHealthChecksUI(options =>
        {
            options.SetEvaluationTimeInSeconds(30); // Check every 30 seconds
            options.MaximumHistoryEntriesPerEndpoint(50);
            options.AddHealthCheckEndpoint("CycleStore API", "/health");
        })
        .AddInMemoryStorage();

        return services;
    }
}

/// <summary>
/// Custom health check for application-specific logic
/// </summary>
public class ApplicationHealthCheck : IHealthCheck
{
    private readonly ILogger<ApplicationHealthCheck> _logger;

    public ApplicationHealthCheck(ILogger<ApplicationHealthCheck> logger)
    {
        _logger = logger;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Add custom health check logic here
            // For example: check if critical services are initialized,
            // check if required configuration is present, etc.

            var isHealthy = true; // Replace with actual health check logic

            if (isHealthy)
            {
                return Task.FromResult(
                    HealthCheckResult.Healthy("Application is running normally."));
            }

            return Task.FromResult(
                HealthCheckResult.Degraded("Application is running but with degraded performance."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Application health check failed");
            return Task.FromResult(
                HealthCheckResult.Unhealthy("Application health check failed.", ex));
        }
    }
}
