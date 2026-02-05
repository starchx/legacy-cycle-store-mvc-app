using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AdventureWorks.Infrastructure.Data;

public class ApplicationDbContextInitialiser
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ApplicationDbContextInitialiser> _logger;

    public ApplicationDbContextInitialiser(ApplicationDbContext context, ILogger<ApplicationDbContextInitialiser> logger)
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
            _logger.LogError(ex, "An error occurred while migrating the database.");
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
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    private async Task TrySeedAsync()
    {
        if (!await _context.ProductCategories.AnyAsync())
        {
            var categories = new List<ProductCategory>
            {
                new ProductCategory { Name = "Bikes" },
                new ProductCategory { Name = "Components" },
                new ProductCategory { Name = "Clothing" },
                new ProductCategory { Name = "Accessories" }
            };

            _context.ProductCategories.AddRange(categories);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Seeded {Count} categories", categories.Count);
        }

        if (!await _context.ProductSubcategories.AnyAsync())
        {
            var bikesCategory = await _context.ProductCategories.FirstAsync(c => c.Name == "Bikes");
            var componentsCategory = await _context.ProductCategories.FirstAsync(c => c.Name == "Components");

            var subcategories = new List<ProductSubcategory>
            {
                new ProductSubcategory { Name = "Mountain Bikes", ProductCategoryId = bikesCategory.Id },
                new ProductSubcategory { Name = "Road Bikes", ProductCategoryId = bikesCategory.Id },
                new ProductSubcategory { Name = "Touring Bikes", ProductCategoryId = bikesCategory.Id },
                new ProductSubcategory { Name = "Handlebars", ProductCategoryId = componentsCategory.Id },
                new ProductSubcategory { Name = "Bottom Brackets", ProductCategoryId = componentsCategory.Id },
                new ProductSubcategory { Name = "Brakes", ProductCategoryId = componentsCategory.Id }
            };

            _context.ProductSubcategories.AddRange(subcategories);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Seeded {Count} subcategories", subcategories.Count);
        }
    }
}
