namespace AdventureWorks.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand : IRequest<Unit>
{
    public int Id { get; init; }
    
    public string Name { get; init; } = string.Empty;
    
    public string ProductNumber { get; init; } = string.Empty;
    
    public bool MakeFlag { get; init; }
    
    public bool FinishedGoodsFlag { get; init; }
    
    public string? Color { get; init; }
    
    public short SafetyStockLevel { get; init; }
    
    public short ReorderPoint { get; init; }
    
    public decimal StandardCost { get; init; }
    
    public decimal ListPrice { get; init; }
    
    public string? Size { get; init; }
    
    public decimal? Weight { get; init; }
    
    public int DaysToManufacture { get; init; }
    
    public string? ProductLine { get; init; }
    
    public string? Class { get; init; }
    
    public string? Style { get; init; }
    
    public int? ProductSubcategoryId { get; init; }
    
    public DateTime SellStartDate { get; init; }
    
    public DateTime? SellEndDate { get; init; }
}
