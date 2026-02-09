using AdventureWorks.Application.Features.Products.Queries.Common;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductByName;

public record GetProductByNameQuery(string Name) : IRequest<ProductDto?>;
