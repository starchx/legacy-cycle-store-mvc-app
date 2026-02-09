using MediatR;

namespace AdventureWorks.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string ProductNumber,
    decimal StandardCost,
    decimal ListPrice,
    short SafetyStockLevel,
    short ReorderPoint,
    DateTime SellStartDate) : IRequest<int>;
