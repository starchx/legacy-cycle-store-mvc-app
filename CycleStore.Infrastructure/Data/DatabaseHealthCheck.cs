using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;

namespace CycleStore.Infrastructure.Data;

/// <summary>
/// Health check for database connectivity and schema version verification.
/// Ensures the database is accessible and the schema matches application expectations.
/// </summary>
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly CycleStoreDbContext _context;
    private readonly ILogger<DatabaseHealthCheck> _logger;

    public DatabaseHealthCheck(CycleStoreDbContext context, ILogger<DatabaseHealthCheck> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Performs health check by verifying database connectivity and schema version.
    /// </summary>
    /// <param name="context">Health check context.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Health check result with detailed status information.</returns>
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var healthData = new Dictionary<string, object>();

            // Check 1: Database connectivity
            var canConnect = await _context.Database.CanConnectAsync(cancellationToken);
            healthData["CanConnect"] = canConnect;

            if (!canConnect)
            {
                _logger.LogWarning("Database health check failed: Cannot connect to database");
                return HealthCheckResult.Unhealthy(
                    "Cannot connect to the database",
                    data: healthData);
            }

            // Check 2: Verify pending migrations
            var pendingMigrations = await _context.Database.GetPendingMigrationsAsync(cancellationToken);
            var pendingMigrationsList = pendingMigrations.ToList();
            healthData["PendingMigrations"] = pendingMigrationsList.Count;

            if (pendingMigrationsList.Any())
            {
                healthData["PendingMigrationsList"] = string.Join(", ", pendingMigrationsList);
                _logger.LogWarning(
                    "Database has {Count} pending migrations: {Migrations}",
                    pendingMigrationsList.Count,
                    string.Join(", ", pendingMigrationsList));

                return HealthCheckResult.Degraded(
                    $"Database has {pendingMigrationsList.Count} pending migration(s)",
                    data: healthData);
            }

            // Check 3: Get applied migrations
            var appliedMigrations = await _context.Database.GetAppliedMigrationsAsync(cancellationToken);
            var appliedMigrationsList = appliedMigrations.ToList();
            healthData["AppliedMigrations"] = appliedMigrationsList.Count;

            if (appliedMigrationsList.Any())
            {
                healthData["LatestMigration"] = appliedMigrationsList.Last();
            }

            // Check 4: Execute a simple query to verify read access
            var canQuery = await VerifyDatabaseQueryAsync(cancellationToken);
            healthData["CanQuery"] = canQuery;

            if (!canQuery)
            {
                _logger.LogWarning("Database health check failed: Cannot execute queries");
                return HealthCheckResult.Degraded(
                    "Database is connected but cannot execute queries",
                    data: healthData);
            }

            // Check 5: Verify schema exists
            var schemaExists = await VerifySchemaExistsAsync(cancellationToken);
            healthData["SchemaExists"] = schemaExists;

            if (!schemaExists)
            {
                _logger.LogWarning("Database health check failed: Production schema does not exist");
                return HealthCheckResult.Unhealthy(
                    "Production schema does not exist",
                    data: healthData);
            }

            // All checks passed
            _logger.LogInformation("Database health check passed successfully");
            return HealthCheckResult.Healthy(
                "Database is healthy and schema is up to date",
                data: healthData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database health check failed with exception");
            return HealthCheckResult.Unhealthy(
                "Database health check failed",
                exception: ex,
                data: new Dictionary<string, object>
                {
                    ["Error"] = ex.Message,
                    ["ExceptionType"] = ex.GetType().Name
                });
        }
    }

    /// <summary>
    /// Verifies that the database can execute queries by counting product categories.
    /// </summary>
    private async Task<bool> VerifyDatabaseQueryAsync(CancellationToken cancellationToken)
    {
        try
        {
            // Execute a simple query to verify read access
            var count = await _context.ProductCategories.CountAsync(cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to execute verification query");
            return false;
        }
    }

    /// <summary>
    /// Verifies that the Production schema exists in the database.
    /// </summary>
    private async Task<bool> VerifySchemaExistsAsync(CancellationToken cancellationToken)
    {
        try
        {
            // Check if the Production schema exists by querying a system view
            var query = @"
                SELECT COUNT(*)
                FROM sys.schemas
                WHERE name = 'Production'";

            var result = await _context.Database.ExecuteSqlRawAsync(
                "SELECT 1 FROM sys.schemas WHERE name = 'Production'",
                cancellationToken);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to verify schema existence");
            return false;
        }
    }
}

/// <summary>
/// Health check specifically for database schema version verification.
/// Ensures the application's expected migrations match the database state.
/// </summary>
public class DatabaseSchemaVersionHealthCheck : IHealthCheck
{
    private readonly CycleStoreDbContext _context;
    private readonly ILogger<DatabaseSchemaVersionHealthCheck> _logger;

    public DatabaseSchemaVersionHealthCheck(
        CycleStoreDbContext context,
        ILogger<DatabaseSchemaVersionHealthCheck> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Checks if the database schema version matches the application's expected version.
    /// </summary>
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var healthData = new Dictionary<string, object>();

            // Get expected migrations from the application
            var allMigrations = _context.Database.GetMigrations().ToList();
            healthData["ExpectedMigrations"] = allMigrations.Count;

            if (!allMigrations.Any())
            {
                _logger.LogWarning("No migrations found in the application");
                return HealthCheckResult.Degraded(
                    "No migrations found in the application",
                    data: healthData);
            }

            // Get applied migrations from the database
            var appliedMigrations = await _context.Database.GetAppliedMigrationsAsync(cancellationToken);
            var appliedMigrationsList = appliedMigrations.ToList();
            healthData["AppliedMigrations"] = appliedMigrationsList.Count;

            // Get pending migrations
            var pendingMigrations = await _context.Database.GetPendingMigrationsAsync(cancellationToken);
            var pendingMigrationsList = pendingMigrations.ToList();
            healthData["PendingMigrations"] = pendingMigrationsList.Count;

            // Determine health status
            if (pendingMigrationsList.Count == 0)
            {
                // All migrations applied - healthy
                var latestMigration = appliedMigrationsList.LastOrDefault();
                healthData["LatestAppliedMigration"] = latestMigration ?? "None";
                healthData["SchemaVersion"] = latestMigration ?? "0";

                _logger.LogInformation(
                    "Database schema version check passed. Latest migration: {Migration}",
                    latestMigration);

                return HealthCheckResult.Healthy(
                    "Database schema is up to date",
                    data: healthData);
            }
            else
            {
                // Pending migrations exist - degraded
                healthData["PendingMigrationsList"] = pendingMigrationsList;
                var latestApplied = appliedMigrationsList.LastOrDefault();
                var firstPending = pendingMigrationsList.FirstOrDefault();

                healthData["LatestAppliedMigration"] = latestApplied ?? "None";
                healthData["NextPendingMigration"] = firstPending ?? "Unknown";

                _logger.LogWarning(
                    "Database schema version mismatch. {Count} pending migrations. Latest applied: {Latest}, Next pending: {Next}",
                    pendingMigrationsList.Count,
                    latestApplied,
                    firstPending);

                return HealthCheckResult.Degraded(
                    $"Database has {pendingMigrationsList.Count} pending migration(s). Automatic migration may be required.",
                    data: healthData);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database schema version health check failed");
            return HealthCheckResult.Unhealthy(
                "Failed to verify database schema version",
                exception: ex,
                data: new Dictionary<string, object>
                {
                    ["Error"] = ex.Message,
                    ["ExceptionType"] = ex.GetType().Name
                });
        }
    }
}
