using MediatR;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProductPrice;

public record UpdateProductPriceCommand(int Id, decimal ListPrice, decimal StandardCost) : IRequest<Unit>;
