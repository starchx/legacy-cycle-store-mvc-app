using CycleStore.Application.Common.Models;
using MediatR;

namespace CycleStore.Application.Features.Products.Queries.GetProductsByCategory;

/// <summary>
/// Query to get products by category ID.
/// </summary>
public class GetProductsByCategoryQuery : IRequest<List<ProductDto>>
{
    public int CategoryId { get; set; }

    public GetProductsByCategoryQuery(int categoryId)
    {
        CategoryId = categoryId;
    }
}
