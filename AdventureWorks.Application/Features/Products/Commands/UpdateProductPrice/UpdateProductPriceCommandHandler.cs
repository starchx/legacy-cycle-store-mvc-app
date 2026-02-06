using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProductPrice;

public class UpdateProductPriceCommandHandler : IRequestHandler<UpdateProductPriceCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductPriceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateProductPriceCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FindAsync(new object[] { request.Id }, cancellationToken);

        if (product == null)
        {
            throw new NotFoundException(nameof(Product), request.Id);
        }

        // Use domain method for business logic
        product.UpdatePrice(request.ListPrice, request.StandardCost);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
