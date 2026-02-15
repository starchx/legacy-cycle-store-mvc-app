using MediatR;

namespace CycleStore.Application.Features.Products.Commands.DeleteProduct;

/// <summary>
/// Command to delete (discontinue) a product.
/// Products are not physically deleted but marked as discontinued.
/// </summary>
public class DeleteProductCommand : IRequest<Unit>
{
    public int Id { get; set; }

    public DeleteProductCommand(int id)
    {
        Id = id;
    }
}
