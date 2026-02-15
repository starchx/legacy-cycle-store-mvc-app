using CycleStore.Domain.Entities;
using CycleStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CycleStore.Infrastructure.Data;

/// <summary>
/// Provides database seeding functionality for the CycleStore application.
/// Seeds initial data for categories, subcategories, and sample products.
/// </summary>
public static class CycleStoreDbContextSeed
{
    /// <summary>
    /// Seeds the database with initial data if it's empty.
    /// </summary>
    /// <param name="context">The database context to seed.</param>
    /// <param name="logger">The logger for tracking seeding operations.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task SeedAsync(CycleStoreDbContext context, ILogger logger)
    {
        try
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Check if data already exists
            if (await context.ProductCategories.AnyAsync())
            {
                logger.LogInformation("Database already contains data. Skipping seed.");
                return;
            }

            logger.LogInformation("Seeding database with initial data...");

            // Seed Categories
            await SeedCategoriesAsync(context, logger);

            // Seed Subcategories
            await SeedSubcategoriesAsync(context, logger);

            // Seed Sample Products
            await SeedProductsAsync(context, logger);

            logger.LogInformation("Database seeding completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    /// <summary>
    /// Seeds product categories.
    /// </summary>
    private static async Task SeedCategoriesAsync(CycleStoreDbContext context, ILogger logger)
    {
        var categories = new[]
        {
            ProductCategory.Create(1, "Bikes"),
            ProductCategory.Create(2, "Components"),
            ProductCategory.Create(3, "Clothing"),
            ProductCategory.Create(4, "Accessories")
        };

        await context.ProductCategories.AddRangeAsync(categories);
        await context.SaveChangesAsync();

        logger.LogInformation("Seeded {Count} categories", categories.Length);
    }

    /// <summary>
    /// Seeds product subcategories.
    /// </summary>
    private static async Task SeedSubcategoriesAsync(CycleStoreDbContext context, ILogger logger)
    {
        var subcategories = new[]
        {
            // Bikes subcategories
            ProductSubcategory.Create(1, "Mountain Bikes", 1),
            ProductSubcategory.Create(2, "Road Bikes", 1),
            ProductSubcategory.Create(3, "Touring Bikes", 1),

            // Components subcategories
            ProductSubcategory.Create(4, "Handlebars", 2),
            ProductSubcategory.Create(5, "Bottom Brackets", 2),
            ProductSubcategory.Create(6, "Brakes", 2),
            ProductSubcategory.Create(7, "Chains", 2),
            ProductSubcategory.Create(8, "Cranksets", 2),
            ProductSubcategory.Create(9, "Derailleurs", 2),
            ProductSubcategory.Create(10, "Forks", 2),
            ProductSubcategory.Create(11, "Headsets", 2),
            ProductSubcategory.Create(12, "Mountain Frames", 2),
            ProductSubcategory.Create(13, "Pedals", 2),
            ProductSubcategory.Create(14, "Road Frames", 2),
            ProductSubcategory.Create(15, "Saddles", 2),
            ProductSubcategory.Create(16, "Touring Frames", 2),
            ProductSubcategory.Create(17, "Wheels", 2),

            // Clothing subcategories
            ProductSubcategory.Create(18, "Bib-Shorts", 3),
            ProductSubcategory.Create(19, "Caps", 3),
            ProductSubcategory.Create(20, "Gloves", 3),
            ProductSubcategory.Create(21, "Jerseys", 3),
            ProductSubcategory.Create(22, "Shorts", 3),
            ProductSubcategory.Create(23, "Socks", 3),
            ProductSubcategory.Create(24, "Tights", 3),
            ProductSubcategory.Create(25, "Vests", 3),

            // Accessories subcategories
            ProductSubcategory.Create(26, "Bike Racks", 4),
            ProductSubcategory.Create(27, "Bike Stands", 4),
            ProductSubcategory.Create(28, "Bottles and Cages", 4),
            ProductSubcategory.Create(29, "Cleaners", 4),
            ProductSubcategory.Create(30, "Fenders", 4),
            ProductSubcategory.Create(31, "Helmets", 4),
            ProductSubcategory.Create(32, "Hydration Packs", 4),
            ProductSubcategory.Create(33, "Lights", 4),
            ProductSubcategory.Create(34, "Locks", 4),
            ProductSubcategory.Create(35, "Panniers", 4),
            ProductSubcategory.Create(36, "Pumps", 4),
            ProductSubcategory.Create(37, "Tire and Tubes", 4)
        };

        await context.ProductSubcategories.AddRangeAsync(subcategories);
        await context.SaveChangesAsync();

        logger.LogInformation("Seeded {Count} subcategories", subcategories.Length);
    }

    /// <summary>
    /// Seeds sample products.
    /// </summary>
    private static async Task SeedProductsAsync(CycleStoreDbContext context, ILogger logger)
    {
        var products = new[]
        {
            // Mountain Bikes
            Product.Create(
                id: 1,
                name: "Mountain-100 Silver, 38",
                productNumber: "BK-M82S-38",
                makeFlag: true,
                finishedGoodsFlag: true,
                color: "Silver",
                safetyStockLevel: 100,
                reorderPoint: 750,
                standardCost: 1912.1544m,
                listPrice: 3399.99m,
                size: "38",
                sizeUnitMeasureCode: "CM",
                weight: 20.35m,
                weightUnitMeasureCode: "LB",
                daysToManufacture: 1,
                productLine: ProductLine.Mountain,
                productClass: ProductClass.High,
                style: ProductStyle.Universal,
                productSubcategoryId: 1,
                sellStartDate: new DateTime(2023, 1, 1)
            ),
            Product.Create(
                id: 2,
                name: "Mountain-100 Silver, 42",
                productNumber: "BK-M82S-42",
                makeFlag: true,
                finishedGoodsFlag: true,
                color: "Silver",
                safetyStockLevel: 100,
                reorderPoint: 750,
                standardCost: 1912.1544m,
                listPrice: 3399.99m,
                size: "42",
                sizeUnitMeasureCode: "CM",
                weight: 20.77m,
                weightUnitMeasureCode: "LB",
                daysToManufacture: 1,
                productLine: ProductLine.Mountain,
                productClass: ProductClass.High,
                style: ProductStyle.Universal,
                productSubcategoryId: 1,
                sellStartDate: new DateTime(2023, 1, 1)
            ),
            Product.Create(
                id: 3,
                name: "Mountain-100 Black, 38",
                productNumber: "BK-M82B-38",
                makeFlag: true,
                finishedGoodsFlag: true,
                color: "Black",
                safetyStockLevel: 100,
                reorderPoint: 750,
                standardCost: 1898.0944m,
                listPrice: 3374.99m,
                size: "38",
                sizeUnitMeasureCode: "CM",
                weight: 20.35m,
                weightUnitMeasureCode: "LB",
                daysToManufacture: 1,
                productLine: ProductLine.Mountain,
                productClass: ProductClass.High,
                style: ProductStyle.Universal,
                productSubcategoryId: 1,
                sellStartDate: new DateTime(2023, 1, 1)
            ),

            // Road Bikes
            Product.Create(
                id: 4,
                name: "Road-150 Red, 48",
                productNumber: "BK-R93R-48",
                makeFlag: true,
                finishedGoodsFlag: true,
                color: "Red",
                safetyStockLevel: 100,
                reorderPoint: 750,
                standardCost: 2171.2942m,
                listPrice: 3578.27m,
                size: "48",
                sizeUnitMeasureCode: "CM",
                weight: 15.00m,
                weightUnitMeasureCode: "LB",
                daysToManufacture: 2,
                productLine: ProductLine.Road,
                productClass: ProductClass.High,
                style: ProductStyle.Universal,
                productSubcategoryId: 2,
                sellStartDate: new DateTime(2023, 1, 1)
            ),
            Product.Create(
                id: 5,
                name: "Road-150 Red, 52",
                productNumber: "BK-R93R-52",
                makeFlag: true,
                finishedGoodsFlag: true,
                color: "Red",
                safetyStockLevel: 100,
                reorderPoint: 750,
                standardCost: 2171.2942m,
                listPrice: 3578.27m,
                size: "52",
                sizeUnitMeasureCode: "CM",
                weight: 15.50m,
                weightUnitMeasureCode: "LB",
                daysToManufacture: 2,
                productLine: ProductLine.Road,
                productClass: ProductClass.High,
                style: ProductStyle.Universal,
                productSubcategoryId: 2,
                sellStartDate: new DateTime(2023, 1, 1)
            ),

            // Components
            Product.Create(
                id: 6,
                name: "HL Mountain Frame - Silver, 38",
                productNumber: "FR-M94S-38",
                makeFlag: true,
                finishedGoodsFlag: false,
                color: "Silver",
                safetyStockLevel: 500,
                reorderPoint: 375,
                standardCost: 739.041m,
                listPrice: 1364.50m,
                size: "38",
                sizeUnitMeasureCode: "CM",
                weight: 2.72m,
                weightUnitMeasureCode: "LB",
                daysToManufacture: 1,
                productLine: ProductLine.Mountain,
                productClass: ProductClass.High,
                style: ProductStyle.Universal,
                productSubcategoryId: 12,
                sellStartDate: new DateTime(2023, 1, 1)
            ),

            // Accessories
            Product.Create(
                id: 7,
                name: "Sport-100 Helmet, Red",
                productNumber: "HL-U509-R",
                makeFlag: false,
                finishedGoodsFlag: true,
                color: "Red",
                safetyStockLevel: 100,
                reorderPoint: 750,
                standardCost: 13.0863m,
                listPrice: 34.99m,
                daysToManufacture: 0,
                productLine: ProductLine.Standard,
                productClass: ProductClass.Low,
                style: ProductStyle.Universal,
                productSubcategoryId: 31,
                sellStartDate: new DateTime(2023, 1, 1)
            ),
            Product.Create(
                id: 8,
                name: "Sport-100 Helmet, Blue",
                productNumber: "HL-U509",
                makeFlag: false,
                finishedGoodsFlag: true,
                color: "Blue",
                safetyStockLevel: 100,
                reorderPoint: 750,
                standardCost: 13.0863m,
                listPrice: 34.99m,
                daysToManufacture: 0,
                productLine: ProductLine.Standard,
                productClass: ProductClass.Low,
                style: ProductStyle.Universal,
                productSubcategoryId: 31,
                sellStartDate: new DateTime(2023, 1, 1)
            )
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        logger.LogInformation("Seeded {Count} sample products", products.Length);
    }
}
