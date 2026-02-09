using AdventureWorks.Application.Common.Models;
using AdventureWorks.Application.Features.Products.Queries.Common;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductsByCategory;

public record GetProductsByCategoryQuery(int SubcategoryId, int PageNumber = 1, int PageSize = 10) 
    : IRequest<PaginatedList<ProductDto>>;
