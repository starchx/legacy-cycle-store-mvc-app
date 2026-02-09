using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Entities;

public class Product : BaseAuditableEntity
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
    
    public int? ProductSubcategoryId { get; set; }
    
    public ProductSubcategory? ProductSubcategory { get; set; }
    
    public int? ProductModelId { get; set; }
    
    public DateTime SellStartDate { get; set; }
    
    public DateTime? SellEndDate { get; set; }
    
    public DateTime? DiscontinuedDate { get; set; }

    public bool IsDiscontinued => DiscontinuedDate.HasValue;

    public bool IsCurrentlyAvailable()
    {
        var now = DateTime.UtcNow;
        return now >= SellStartDate && 
               (!SellEndDate.HasValue || now <= SellEndDate.Value) && 
               !IsDiscontinued;
    }
}
