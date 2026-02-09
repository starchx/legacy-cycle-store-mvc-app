using MediatR;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductColors;

public record GetProductColorsQuery : IRequest<List<string>>;
