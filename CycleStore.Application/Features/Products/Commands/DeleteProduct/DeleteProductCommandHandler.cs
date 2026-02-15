using CycleStore.Application.Common.Exceptions;
using CycleStore.Application.Common.Interfaces;
using CycleStore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Application.Features.Products.Commands.DeleteProduct;

/// <summary>
/// Handler for DeleteProductCommand.
/// Discontinues a product rather than physically deleting it.
/// </summary>
public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Unit>
{
    private readonly ICycleStoreDbContext _context;

    public DeleteProductCommandHandler(ICycleStoreDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product == null)
        {
            throw new NotFoundException(nameof(Product), request.Id);
        }

        // Use domain method to discontinue the product
        product.Discontinue();

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
