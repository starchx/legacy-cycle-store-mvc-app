using MediatR;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductColors;

public record GetProductColorsQuery(int CategoryId) : IRequest<List<string>>;
