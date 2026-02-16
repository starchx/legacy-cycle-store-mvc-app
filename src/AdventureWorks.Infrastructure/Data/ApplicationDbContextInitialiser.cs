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

    public async Task InitialiseAsync()
    {
        try
        {
            await _context.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the database.");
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
        // Seed product categories if not exists
        if (!await _context.ProductCategories.AnyAsync())
        {
            var categories = new[]
            {
                new ProductCategory("Bikes"),
                new ProductCategory("Components"),
                new ProductCategory("Clothing"),
                new ProductCategory("Accessories")
            };

            _context.ProductCategories.AddRange(categories);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Seeded {Count} product categories", categories.Length);
        }

        // Seed product subcategories if not exists
        if (!await _context.ProductSubcategories.AnyAsync())
        {
            // Get category IDs
            var bikesCategory = await _context.ProductCategories
                .FirstOrDefaultAsync(c => c.Name == "Bikes");
            var componentsCategory = await _context.ProductCategories
                .FirstOrDefaultAsync(c => c.Name == "Components");
            var clothingCategory = await _context.ProductCategories
                .FirstOrDefaultAsync(c => c.Name == "Clothing");
            var accessoriesCategory = await _context.ProductCategories
                .FirstOrDefaultAsync(c => c.Name == "Accessories");

            var subcategories = new List<ProductSubcategory>();

            if (bikesCategory != null)
            {
                subcategories.AddRange(new[]
                {
                    new ProductSubcategory(bikesCategory.Id, "Mountain Bikes"),
                    new ProductSubcategory(bikesCategory.Id, "Road Bikes"),
                    new ProductSubcategory(bikesCategory.Id, "Touring Bikes")
                });
            }

            if (componentsCategory != null)
            {
                subcategories.AddRange(new[]
                {
                    new ProductSubcategory(componentsCategory.Id, "Handlebars"),
                    new ProductSubcategory(componentsCategory.Id, "Bottom Brackets"),
                    new ProductSubcategory(componentsCategory.Id, "Brakes"),
                    new ProductSubcategory(componentsCategory.Id, "Chains"),
                    new ProductSubcategory(componentsCategory.Id, "Derailleurs"),
                    new ProductSubcategory(componentsCategory.Id, "Forks"),
                    new ProductSubcategory(componentsCategory.Id, "Headsets"),
                    new ProductSubcategory(componentsCategory.Id, "Mountain Frames"),
                    new ProductSubcategory(componentsCategory.Id, "Pedals"),
                    new ProductSubcategory(componentsCategory.Id, "Road Frames"),
                    new ProductSubcategory(componentsCategory.Id, "Saddles"),
                    new ProductSubcategory(componentsCategory.Id, "Touring Frames"),
                    new ProductSubcategory(componentsCategory.Id, "Wheels")
                });
            }

            if (clothingCategory != null)
            {
                subcategories.AddRange(new[]
                {
                    new ProductSubcategory(clothingCategory.Id, "Bib-Shorts"),
                    new ProductSubcategory(clothingCategory.Id, "Caps"),
                    new ProductSubcategory(clothingCategory.Id, "Gloves"),
                    new ProductSubcategory(clothingCategory.Id, "Jerseys"),
                    new ProductSubcategory(clothingCategory.Id, "Shorts"),
                    new ProductSubcategory(clothingCategory.Id, "Socks"),
                    new ProductSubcategory(clothingCategory.Id, "Tights"),
                    new ProductSubcategory(clothingCategory.Id, "Vests")
                });
            }

            if (accessoriesCategory != null)
            {
                subcategories.AddRange(new[]
                {
                    new ProductSubcategory(accessoriesCategory.Id, "Bike Racks"),
                    new ProductSubcategory(accessoriesCategory.Id, "Bike Stands"),
                    new ProductSubcategory(accessoriesCategory.Id, "Bottles and Cages"),
                    new ProductSubcategory(accessoriesCategory.Id, "Cleaners"),
                    new ProductSubcategory(accessoriesCategory.Id, "Fenders"),
                    new ProductSubcategory(accessoriesCategory.Id, "Helmets"),
                    new ProductSubcategory(accessoriesCategory.Id, "Hydration Packs"),
                    new ProductSubcategory(accessoriesCategory.Id, "Lights"),
                    new ProductSubcategory(accessoriesCategory.Id, "Locks"),
                    new ProductSubcategory(accessoriesCategory.Id, "Panniers"),
                    new ProductSubcategory(accessoriesCategory.Id, "Pumps"),
                    new ProductSubcategory(accessoriesCategory.Id, "Tires and Tubes")
                });
            }

            if (subcategories.Any())
            {
                _context.ProductSubcategories.AddRange(subcategories);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Seeded {Count} product subcategories", subcategories.Count);
            }
        }
    }
}
