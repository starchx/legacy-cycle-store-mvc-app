using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CycleStore.Infrastructure.Data;

/// <summary>
/// Handles database initialization including creation, migration, and seeding.
/// This class provides functionality to ensure the database is ready for use on application startup.
/// </summary>
public static class DatabaseInitializer
{
    /// <summary>
    /// Initializes the database by applying migrations and seeding initial data.
    /// </summary>
    /// <param name="serviceProvider">The service provider for resolving dependencies.</param>
    /// <param name="applyMigrations">Whether to automatically apply pending migrations (default: true for development).</param>
    /// <param name="seedData">Whether to seed initial data (default: true).</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task InitializeAsync(
        IServiceProvider serviceProvider,
        bool applyMigrations = true,
        bool seedData = true)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        try
        {
            var context = services.GetRequiredService<CycleStoreDbContext>();
            var logger = services.GetRequiredService<ILogger<CycleStoreDbContext>>();

            logger.LogInformation("Starting database initialization...");

            // Step 1: Verify database connectivity
            var canConnect = await VerifyConnectionAsync(context, logger);
            if (!canConnect)
            {
                logger.LogError("Cannot connect to database. Initialization aborted.");
                throw new InvalidOperationException("Database connection failed. Please verify connection string and database availability.");
            }

            // Step 2: Display current database state
            await LogDatabaseStateAsync(context, logger);

            // Step 3: Apply any pending migrations (if enabled)
            if (applyMigrations)
            {
                await ApplyMigrationsAsync(context, logger);
            }
            else
            {
                await CheckMigrationsAsync(context, logger);
            }

            // Step 4: Verify schema integrity
            await VerifySchemaIntegrityAsync(context, logger);

            // Step 5: Seed initial data (if enabled)
            if (seedData)
            {
                await CycleStoreDbContextSeed.SeedAsync(context, logger);
            }

            logger.LogInformation("✓ Database initialization completed successfully.");
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<CycleStoreDbContext>>();
            logger.LogError(ex, "✗ An error occurred while initializing the database.");
            throw;
        }
    }

    /// <summary>
    /// Verifies database connectivity with retry logic.
    /// </summary>
    private static async Task<bool> VerifyConnectionAsync(CycleStoreDbContext context, ILogger logger)
    {
        try
        {
            logger.LogInformation("Verifying database connection...");
            var canConnect = await context.Database.CanConnectAsync();

            if (canConnect)
            {
                logger.LogInformation("✓ Database connection verified successfully.");
                return true;
            }

            logger.LogWarning("✗ Unable to connect to the database.");
            return false;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "✗ Database connection verification failed.");
            return false;
        }
    }

    /// <summary>
    /// Logs the current state of the database including migrations and schema version.
    /// </summary>
    private static async Task LogDatabaseStateAsync(CycleStoreDbContext context, ILogger logger)
    {
        try
        {
            logger.LogInformation("Current database state:");

            // Log applied migrations
            var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
            var appliedList = appliedMigrations.ToList();
            logger.LogInformation("  - Applied migrations: {Count}", appliedList.Count);
            if (appliedList.Any())
            {
                logger.LogInformation("  - Latest migration: {Migration}", appliedList.Last());
            }

            // Log pending migrations
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            var pendingList = pendingMigrations.ToList();
            logger.LogInformation("  - Pending migrations: {Count}", pendingList.Count);
            if (pendingList.Any())
            {
                foreach (var migration in pendingList)
                {
                    logger.LogInformation("    • {Migration}", migration);
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to retrieve database state information.");
        }
    }

    /// <summary>
    /// Applies any pending migrations to the database.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <param name="logger">The logger for tracking migration operations.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task ApplyMigrationsAsync(CycleStoreDbContext context, ILogger logger)
    {
        try
        {
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            var pendingMigrationsList = pendingMigrations.ToList();

            if (pendingMigrationsList.Any())
            {
                logger.LogInformation("Applying {Count} pending migrations...", pendingMigrationsList.Count);

                foreach (var migration in pendingMigrationsList)
                {
                    logger.LogInformation("  - {Migration}", migration);
                }

                await context.Database.MigrateAsync();

                logger.LogInformation("✓ Migrations applied successfully.");
            }
            else
            {
                logger.LogInformation("✓ No pending migrations found. Database is up to date.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "✗ An error occurred while applying migrations.");
            throw;
        }
    }

    /// <summary>
    /// Checks for pending migrations without applying them (production mode).
    /// </summary>
    private static async Task CheckMigrationsAsync(CycleStoreDbContext context, ILogger logger)
    {
        try
        {
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            var pendingMigrationsList = pendingMigrations.ToList();

            if (pendingMigrationsList.Any())
            {
                logger.LogWarning(
                    "⚠ Found {Count} pending migrations. Automatic migration is disabled. " +
                    "Please apply migrations manually using the migration bundle or SQL scripts.",
                    pendingMigrationsList.Count);

                foreach (var migration in pendingMigrationsList)
                {
                    logger.LogWarning("    • {Migration}", migration);
                }
            }
            else
            {
                logger.LogInformation("✓ Database schema is up to date.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "✗ An error occurred while checking migrations.");
            throw;
        }
    }

    /// <summary>
    /// Verifies basic schema integrity by checking for essential tables.
    /// </summary>
    private static async Task VerifySchemaIntegrityAsync(CycleStoreDbContext context, ILogger logger)
    {
        try
        {
            logger.LogInformation("Verifying schema integrity...");

            // Check for essential tables by attempting to query them
            var categoryCount = await context.ProductCategories.CountAsync();
            var subcategoryCount = await context.ProductSubcategories.CountAsync();
            var productCount = await context.Products.CountAsync();

            logger.LogInformation("✓ Schema integrity verified:");
            logger.LogInformation("  - ProductCategories: {Count} records", categoryCount);
            logger.LogInformation("  - ProductSubcategories: {Count} records", subcategoryCount);
            logger.LogInformation("  - Products: {Count} records", productCount);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "✗ Schema integrity verification failed. Database schema may be incomplete or corrupted.");
            throw;
        }
    }

    /// <summary>
    /// Checks if the database can be connected to.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <param name="logger">The logger for tracking connection checks.</param>
    /// <returns>True if the database connection is successful, false otherwise.</returns>
    public static async Task<bool> CanConnectAsync(CycleStoreDbContext context, ILogger logger)
    {
        try
        {
            logger.LogInformation("Testing database connection...");
            var canConnect = await context.Database.CanConnectAsync();

            if (canConnect)
            {
                logger.LogInformation("✓ Database connection successful.");
            }
            else
            {
                logger.LogWarning("✗ Unable to connect to the database.");
            }

            return canConnect;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "✗ An error occurred while testing the database connection.");
            return false;
        }
    }

    /// <summary>
    /// Gets detailed information about the current database state.
    /// </summary>
    public static async Task<DatabaseInfo> GetDatabaseInfoAsync(CycleStoreDbContext context)
    {
        var info = new DatabaseInfo();

        try
        {
            info.CanConnect = await context.Database.CanConnectAsync();

            if (info.CanConnect)
            {
                info.AppliedMigrations = (await context.Database.GetAppliedMigrationsAsync()).ToList();
                info.PendingMigrations = (await context.Database.GetPendingMigrationsAsync()).ToList();
                info.AllMigrations = context.Database.GetMigrations().ToList();
            }
        }
        catch (Exception ex)
        {
            info.Error = ex.Message;
        }

        return info;
    }
}

/// <summary>
/// Contains information about the current database state.
/// </summary>
public class DatabaseInfo
{
    public bool CanConnect { get; set; }
    public List<string> AppliedMigrations { get; set; } = new();
    public List<string> PendingMigrations { get; set; } = new();
    public List<string> AllMigrations { get; set; } = new();
    public string? Error { get; set; }

    public bool IsUpToDate => CanConnect && !PendingMigrations.Any();
    public string LatestAppliedMigration => AppliedMigrations.LastOrDefault() ?? "None";
    public string SchemaVersion => LatestAppliedMigration;
}
