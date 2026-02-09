using MediatR;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProductPrice;

public record UpdateProductPriceCommand(int Id, decimal NewListPrice) : IRequest<Unit>;
