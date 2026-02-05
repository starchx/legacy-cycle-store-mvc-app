using AdventureWorks.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductColors;

public class GetProductColorsQueryHandler : IRequestHandler<GetProductColorsQuery, List<string>>
{
    private readonly IApplicationDbContext _context;

    public GetProductColorsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<string>> Handle(GetProductColorsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.Color != null && p.ProductSubcategoryId != null)
            .Select(p => p.Color!)
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}
