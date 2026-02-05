using MediatR;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand : IRequest
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string ProductNumber { get; init; } = string.Empty;
    public decimal StandardCost { get; init; }
    public decimal ListPrice { get; init; }
    public string? Color { get; init; }
    public string? Size { get; init; }
}
