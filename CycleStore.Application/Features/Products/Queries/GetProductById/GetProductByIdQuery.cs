using CycleStore.Application.Common.Models;
using MediatR;

namespace CycleStore.Application.Features.Products.Queries.GetProductById;

/// <summary>
/// Query to get a product by its ID.
/// </summary>
public class GetProductByIdQuery : IRequest<ProductDto?>
{
    public int Id { get; set; }

    public GetProductByIdQuery(int id)
    {
        Id = id;
    }
}
