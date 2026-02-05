namespace AdventureWorks.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string ProductNumber { get; set; } = string.Empty;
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
    public int? ProductSubcategoryID { get; set; }
    public int? ProductModelID { get; set; }
    public DateTime SellStartDate { get; set; }
    public DateTime? SellEndDate { get; set; }
    public DateTime? DiscontinuedDate { get; set; }

    // Business methods
    public bool IsDiscontinued()
    {
        return DiscontinuedDate.HasValue;
    }

    public bool IsAvailableForSale()
    {
        var now = DateTime.UtcNow;
        return now >= SellStartDate && 
               (!SellEndDate.HasValue || now <= SellEndDate.Value) && 
               !IsDiscontinued();
    }

    public void UpdatePrice(decimal newListPrice, decimal newStandardCost)
    {
        if (newListPrice < 0)
            throw new ArgumentException("List price cannot be negative", nameof(newListPrice));
        
        if (newStandardCost < 0)
            throw new ArgumentException("Standard cost cannot be negative", nameof(newStandardCost));

        ListPrice = newListPrice;
        StandardCost = newStandardCost;
        ModifiedDate = DateTime.UtcNow;
    }

    public void Discontinue()
    {
        DiscontinuedDate = DateTime.UtcNow;
        ModifiedDate = DateTime.UtcNow;
    }
}
