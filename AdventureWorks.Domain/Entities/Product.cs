using AdventureWorks.Domain.Common;
using AdventureWorks.Domain.Events;
using AdventureWorks.Domain.Exceptions;

namespace AdventureWorks.Domain.Entities;

public class Product : BaseEntity
{
    public Product()
    {
        Name = string.Empty;
        ProductNumber = string.Empty;
        SellStartDate = DateTime.UtcNow;
    }

    public string Name { get; set; }
    public string ProductNumber { get; set; }
    public bool MakeFlag { get; set; }
    public bool FinishedGoodsFlag { get; set; }
    public string? Color { get; set; }
    public short SafetyStockLevel { get; set; }
    public short ReorderPoint { get; set; }
    public decimal StandardCost { get; set; }
    public decimal ListPrice { get; set; }
    public string? Size { get; set; }
    public string? SizeUnitMeasureCode { get; set; }
    public string? WeightUnitMeasureCode { get; set; }
    public decimal? Weight { get; set; }
    public int DaysToManufacture { get; set; }
    public string? ProductLine { get; set; }
    public string? Class { get; set; }
    public string? Style { get; set; }
    public int? ProductSubcategoryId { get; set; }
    public int? ProductModelId { get; set; }
    public DateTime SellStartDate { get; set; }
    public DateTime? SellEndDate { get; set; }
    public DateTime? DiscontinuedDate { get; set; }

    public ProductSubcategory? Subcategory { get; set; }

    public void Discontinue()
    {
        if (DiscontinuedDate.HasValue)
        {
            throw new InvalidProductException("Product is already discontinued.");
        }

        DiscontinuedDate = DateTime.UtcNow;
        SellEndDate = DateTime.UtcNow;
    }

    public void UpdatePrice(decimal newListPrice, decimal newStandardCost)
    {
        if (newListPrice <= 0)
        {
            throw new InvalidProductException("List price must be greater than zero.");
        }

        if (newStandardCost < 0)
        {
            throw new InvalidProductException("Standard cost cannot be negative.");
        }

        if (newListPrice < newStandardCost)
        {
            throw new InvalidProductException("List price cannot be less than standard cost.");
        }

        ListPrice = newListPrice;
        StandardCost = newStandardCost;
        
        AddDomainEvent(new ProductUpdatedEvent(Id));
    }

    public void MarkAsCreated()
    {
        AddDomainEvent(new ProductCreatedEvent(Id, Name));
    }
}
