using MediatR;

namespace AdventureWorks.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand : IRequest<int>
{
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
    public int? ProductSubcategoryId { get; init; }
}
