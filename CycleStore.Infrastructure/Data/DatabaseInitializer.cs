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
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        try
        {
            var context = services.GetRequiredService<CycleStoreDbContext>();
            var logger = services.GetRequiredService<ILogger<CycleStoreDbContext>>();

            logger.LogInformation("Initializing database...");

            // Apply any pending migrations
            await ApplyMigrationsAsync(context, logger);

            // Seed initial data
            await CycleStoreDbContextSeed.SeedAsync(context, logger);

            logger.LogInformation("Database initialization completed successfully.");
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<CycleStoreDbContext>>();
            logger.LogError(ex, "An error occurred while initializing the database.");
            throw;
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

                logger.LogInformation("Migrations applied successfully.");
            }
            else
            {
                logger.LogInformation("No pending migrations found.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while applying migrations.");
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
                logger.LogInformation("Database connection successful.");
            }
            else
            {
                logger.LogWarning("Unable to connect to the database.");
            }

            return canConnect;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while testing the database connection.");
            return false;
        }
    }
}
