using MediatR;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProductColor;

public record UpdateProductColorCommand(int Id, string? Color) : IRequest<Unit>;
