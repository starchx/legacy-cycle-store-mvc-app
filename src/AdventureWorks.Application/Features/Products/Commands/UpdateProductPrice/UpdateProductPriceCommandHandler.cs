using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Common.Interfaces;
using MediatR;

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
        var product = _context.Products.FirstOrDefault(p => p.Id == request.Id);

        if (product == null)
        {
            throw new NotFoundException($"Product with ID {request.Id} not found");
        }

        product.UpdatePrice(request.NewListPrice);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
