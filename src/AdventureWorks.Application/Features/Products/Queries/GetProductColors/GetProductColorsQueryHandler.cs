using AdventureWorks.Application.Common.Interfaces;
using MediatR;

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
        return await Task.FromResult(_context.Products
            .Where(p => p.Color != null)
            .Select(p => p.Color!)
            .Distinct()
            .OrderBy(c => c)
            .ToList());
    }
}
