using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Common.Interfaces;
using MediatR;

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
        var product = _context.Products.FirstOrDefault(p => p.Id == request.Id);

        if (product == null)
        {
            throw new NotFoundException($"Product with ID {request.Id} not found");
        }

        product.Discontinue();

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
