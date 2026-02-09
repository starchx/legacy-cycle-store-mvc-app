using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Common.Interfaces;
using MediatR;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProductColor;

public class UpdateProductColorCommandHandler : IRequestHandler<UpdateProductColorCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductColorCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateProductColorCommand request, CancellationToken cancellationToken)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == request.Id);

        if (product == null)
        {
            throw new NotFoundException($"Product with ID {request.Id} not found");
        }

        product.UpdateColor(request.Color);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
