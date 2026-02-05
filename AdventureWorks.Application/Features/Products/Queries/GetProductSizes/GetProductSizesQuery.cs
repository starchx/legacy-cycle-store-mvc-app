using MediatR;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductSizes;

public record GetProductSizesQuery(int CategoryId) : IRequest<List<string>>;
