using MediatR;

namespace AdventureWorks.Application.Features.Products.Commands.DiscontinueProduct;

public record DiscontinueProductCommand(int Id) : IRequest<Unit>;
