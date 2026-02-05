using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AdventureWorks.Infrastructure.Data;

public class ApplicationDbContextInitialiser
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ApplicationDbContextInitialiser> _logger;

    public ApplicationDbContextInitialiser(
        ApplicationDbContext context,
        ILogger<ApplicationDbContextInitialiser> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task MigrateAsync()
    {
        try
        {
            await _context.Database.MigrateAsync();
            _logger.LogInformation("Database migration completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while migrating the database");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await SeedCategoriesAsync();
            _logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private async Task SeedCategoriesAsync()
    {
        // Check if categories already exist (idempotent seeding)
        if (await _context.ProductCategories.AnyAsync())
        {
            _logger.LogInformation("Database already contains product categories, skipping seed");
            return;
        }

        // Seed default product categories
        var categories = new List<ProductCategory>
        {
            new ProductCategory { Name = "Bikes", RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.UtcNow },
            new ProductCategory { Name = "Components", RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.UtcNow },
            new ProductCategory { Name = "Clothing", RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.UtcNow },
            new ProductCategory { Name = "Accessories", RowGuid = Guid.NewGuid(), ModifiedDate = DateTime.UtcNow }
        };

        _context.ProductCategories.AddRange(categories);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {Count} product categories", categories.Count);
    }
}
