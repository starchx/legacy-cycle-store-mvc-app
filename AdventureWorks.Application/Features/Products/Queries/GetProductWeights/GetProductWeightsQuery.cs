using MediatR;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductWeights;

public record GetProductWeightsQuery(int CategoryId) : IRequest<List<decimal>>;
