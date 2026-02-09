using AdventureWorks.Domain.Common;
using AdventureWorks.Domain.Events;

namespace AdventureWorks.Domain.Entities;

public class Product : BaseAuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string ProductNumber { get; private set; } = string.Empty;
    public bool MakeFlag { get; private set; }
    public bool FinishedGoodsFlag { get; private set; }
    public string? Color { get; private set; }
    public short SafetyStockLevel { get; private set; }
    public short ReorderPoint { get; private set; }
    public decimal StandardCost { get; private set; }
    public decimal ListPrice { get; private set; }
    public string? Size { get; private set; }
    public string? SizeUnitMeasureCode { get; private set; }
    public string? WeightUnitMeasureCode { get; private set; }
    public decimal? Weight { get; private set; }
    public int DaysToManufacture { get; private set; }
    public string? ProductLine { get; private set; }
    public string? Class { get; private set; }
    public string? Style { get; private set; }
    public int? ProductSubcategoryID { get; private set; }
    public int? ProductModelID { get; private set; }
    public DateTime SellStartDate { get; private set; }
    public DateTime? SellEndDate { get; private set; }
    public DateTime? DiscontinuedDate { get; private set; }

    // Navigation properties
    public ProductSubcategory? ProductSubcategory { get; private set; }

    // Constructor for EF Core
    private Product()
    {
    }

    // Factory method for creating new products
    public static Product Create(
        string name,
        string productNumber,
        decimal standardCost,
        decimal listPrice,
        short safetyStockLevel,
        short reorderPoint,
        DateTime sellStartDate)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name cannot be empty", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(productNumber))
        {
            throw new ArgumentException("Product number cannot be empty", nameof(productNumber));
        }

        if (listPrice < 0)
        {
            throw new ArgumentException("List price cannot be negative", nameof(listPrice));
        }

        if (standardCost < 0)
        {
            throw new ArgumentException("Standard cost cannot be negative", nameof(standardCost));
        }

        var product = new Product
        {
            Name = name,
            ProductNumber = productNumber,
            StandardCost = standardCost,
            ListPrice = listPrice,
            SafetyStockLevel = safetyStockLevel,
            ReorderPoint = reorderPoint,
            SellStartDate = sellStartDate,
            MakeFlag = false,
            FinishedGoodsFlag = true,
            DaysToManufacture = 0,
            RowGuid = Guid.NewGuid(),
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow
        };

        product.AddDomainEvent(new ProductCreatedEvent(product));

        return product;
    }

    // Domain methods
    public void UpdatePrice(decimal newListPrice)
    {
        if (newListPrice < 0)
        {
            throw new ArgumentException("List price cannot be negative", nameof(newListPrice));
        }

        ListPrice = newListPrice;
        ModifiedDate = DateTime.UtcNow;
    }

    public void Discontinue()
    {
        if (DiscontinuedDate.HasValue)
        {
            throw new InvalidOperationException("Product is already discontinued");
        }

        DiscontinuedDate = DateTime.UtcNow;
        SellEndDate = DateTime.UtcNow;
        ModifiedDate = DateTime.UtcNow;
    }

    public void UpdateColor(string? color)
    {
        Color = color;
        ModifiedDate = DateTime.UtcNow;
    }

    public bool IsAvailable()
    {
        var now = DateTime.UtcNow;
        return SellStartDate <= now &&
               (!SellEndDate.HasValue || SellEndDate.Value >= now) &&
               !DiscontinuedDate.HasValue;
    }
}
