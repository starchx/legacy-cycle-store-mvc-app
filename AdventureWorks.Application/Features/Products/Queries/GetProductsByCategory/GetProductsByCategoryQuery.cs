using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductsByCategory;

public record GetProductsByCategoryQuery(string CategoryName) : IRequest<List<ProductDto>>;
