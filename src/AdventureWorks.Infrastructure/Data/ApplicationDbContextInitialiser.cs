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

        var seedDate = new DateTime(1998, 6, 1, 0, 0, 0, DateTimeKind.Utc);

        // Seed product categories
        var categories = new List<ProductCategory>
        {
            new ProductCategory { Name = "Bikes", RowGuid = Guid.Parse("cfbda25c-df71-47a7-b81b-64ee161aa37c"), ModifiedDate = seedDate, CreatedDate = seedDate },
            new ProductCategory { Name = "Components", RowGuid = Guid.Parse("c657828d-d808-4aba-91a3-af2ce02300e9"), ModifiedDate = seedDate, CreatedDate = seedDate },
            new ProductCategory { Name = "Clothing", RowGuid = Guid.Parse("10a7c342-ca82-48d4-8a38-46a2eb089b74"), ModifiedDate = seedDate, CreatedDate = seedDate },
            new ProductCategory { Name = "Accessories", RowGuid = Guid.Parse("2be3be36-d9a2-4eee-b593-ed895d97c2a6"), ModifiedDate = seedDate, CreatedDate = seedDate }
        };

        _context.ProductCategories.AddRange(categories);
        await _context.SaveChangesAsync();

        // Seed product subcategories
        var subcategories = new List<ProductSubcategory>
        {
            new ProductSubcategory { ProductCategoryId = categories[0].Id, Name = "Mountain Bikes", RowGuid = Guid.Parse("2d364ade-264a-433c-b092-4fcbf3804e01"), ModifiedDate = seedDate, CreatedDate = seedDate },
            new ProductSubcategory { ProductCategoryId = categories[0].Id, Name = "Road Bikes", RowGuid = Guid.Parse("000310c0-bcc8-42c4-b0c3-45ae611af06b"), ModifiedDate = seedDate, CreatedDate = seedDate },
            new ProductSubcategory { ProductCategoryId = categories[0].Id, Name = "Touring Bikes", RowGuid = Guid.Parse("02c5061d-ecdc-4274-b5f1-e91d76bc3f37"), ModifiedDate = seedDate, CreatedDate = seedDate }
        };

        _context.ProductSubcategories.AddRange(subcategories);
        await _context.SaveChangesAsync();

        // Seed sample products from the original database
        var products = new List<Product>
        {
            new Product
            {
                Name = "Mountain-400-W Silver, 38",
                ProductNumber = "BK-M38S-38",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                Color = "Silver",
                SafetyStockLevel = 100,
                ReorderPoint = 75,
                StandardCost = 419.7784m,
                ListPrice = 769.4900m,
                Size = "38",
                Weight = 26.35m,
                DaysToManufacture = 4,
                ProductLine = "M",
                Class = "M",
                Style = "W",
                ProductSubcategoryId = subcategories[0].Id,
                SellStartDate = new DateTime(2003, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                RowGuid = Guid.Parse("7a927632-99a4-4f24-adce-0062d2d113d9"),
                ModifiedDate = seedDate,
                CreatedDate = seedDate
            },
            new Product
            {
                Name = "Mountain-500 Silver, 40",
                ProductNumber = "BK-M18S-40",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                Color = "Silver",
                SafetyStockLevel = 100,
                ReorderPoint = 75,
                StandardCost = 308.2179m,
                ListPrice = 564.9900m,
                Size = "40",
                Weight = 27.35m,
                DaysToManufacture = 4,
                ProductLine = "M",
                Class = "L",
                Style = "U",
                ProductSubcategoryId = subcategories[0].Id,
                SellStartDate = new DateTime(2003, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                RowGuid = Guid.Parse("b96c057b-6416-4851-8d59-bcb37c8e6e51"),
                ModifiedDate = seedDate,
                CreatedDate = seedDate
            },
            new Product
            {
                Name = "Mountain-500 Black, 40",
                ProductNumber = "BK-M18B-40",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                Color = "Black",
                SafetyStockLevel = 100,
                ReorderPoint = 75,
                StandardCost = 294.5797m,
                ListPrice = 539.9900m,
                Size = "40",
                Weight = 27.35m,
                DaysToManufacture = 4,
                ProductLine = "M",
                Class = "L",
                Style = "U",
                ProductSubcategoryId = subcategories[0].Id,
                SellStartDate = new DateTime(2003, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                RowGuid = Guid.Parse("28287157-3f06-487b-8531-bee8a37329e4"),
                ModifiedDate = seedDate,
                CreatedDate = seedDate
            },
            new Product
            {
                Name = "Road-750 Black, 44",
                ProductNumber = "BK-R19B-44",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                Color = "Black",
                SafetyStockLevel = 100,
                ReorderPoint = 75,
                StandardCost = 343.6496m,
                ListPrice = 539.9900m,
                Size = "44",
                Weight = 19.77m,
                DaysToManufacture = 4,
                ProductLine = "R",
                Class = "L",
                Style = "U",
                ProductSubcategoryId = subcategories[1].Id,
                SellStartDate = new DateTime(2003, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                RowGuid = Guid.Parse("44ce4802-409f-43ab-9b27-ca53421805be"),
                ModifiedDate = seedDate,
                CreatedDate = seedDate
            },
            new Product
            {
                Name = "Road-750 Black, 48",
                ProductNumber = "BK-R19B-48",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                Color = "Black",
                SafetyStockLevel = 100,
                ReorderPoint = 75,
                StandardCost = 343.6496m,
                ListPrice = 539.9900m,
                Size = "48",
                Weight = 20.13m,
                DaysToManufacture = 4,
                ProductLine = "R",
                Class = "L",
                Style = "U",
                ProductSubcategoryId = subcategories[1].Id,
                SellStartDate = new DateTime(2003, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                RowGuid = Guid.Parse("3de9a212-1d49-40b6-b10a-f564d981dbde"),
                ModifiedDate = seedDate,
                CreatedDate = seedDate
            }
        };

        _context.Products.AddRange(products);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Database seeded successfully");
    }
}
