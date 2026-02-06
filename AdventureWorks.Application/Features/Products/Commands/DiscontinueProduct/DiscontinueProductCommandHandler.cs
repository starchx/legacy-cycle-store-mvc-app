using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.Products.Commands.DiscontinueProduct;

public class DiscontinueProductCommandHandler : IRequestHandler<DiscontinueProductCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DiscontinueProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DiscontinueProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FindAsync(new object[] { request.Id }, cancellationToken);

        if (product == null)
        {
            throw new NotFoundException(nameof(Product), request.Id);
        }

        // Use domain method for business logic
        product.Discontinue();

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
