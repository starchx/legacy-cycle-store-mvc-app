using AdventureWorks.Domain.Entities;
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
            await TrySeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private async Task TrySeedAsync()
    {
        // Check if data already exists
        if (_context.ProductCategories.Any())
        {
            return;
        }

        // Seed product categories
        var bikesCategory = new ProductCategory
        {
            Name = "Bikes",
            RowGuid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow,
            CreatedDate = DateTime.UtcNow
        };

        var componentsCategory = new ProductCategory
        {
            Name = "Components",
            RowGuid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow,
            CreatedDate = DateTime.UtcNow
        };

        var clothingCategory = new ProductCategory
        {
            Name = "Clothing",
            RowGuid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow,
            CreatedDate = DateTime.UtcNow
        };

        _context.ProductCategories.AddRange(bikesCategory, componentsCategory, clothingCategory);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Database seeded successfully");
    }
}
