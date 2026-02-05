using AdventureWorks.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductWeights;

public class GetProductWeightsQueryHandler : IRequestHandler<GetProductWeightsQuery, List<decimal>>
{
    private readonly IApplicationDbContext _context;

    public GetProductWeightsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<decimal>> Handle(GetProductWeightsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.Weight != null)
            .Select(p => p.Weight!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}
