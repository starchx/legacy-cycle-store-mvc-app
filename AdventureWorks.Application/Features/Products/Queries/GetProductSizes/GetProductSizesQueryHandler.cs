using AdventureWorks.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductSizes;

public class GetProductSizesQueryHandler : IRequestHandler<GetProductSizesQuery, List<string>>
{
    private readonly IApplicationDbContext _context;

    public GetProductSizesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<string>> Handle(GetProductSizesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.Size != null)
            .Select(p => p.Size!)
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}
