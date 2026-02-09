using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductsByCategory;

public record GetProductsByCategoryQuery(int CategoryId) : IRequest<List<ProductDto>>;
