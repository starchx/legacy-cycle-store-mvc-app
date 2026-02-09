using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Features.ProductSubcategories.Queries.Common;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.ProductSubcategories.Queries.GetSubcategoryByName;

public class GetSubcategoryByNameQueryHandler 
    : IRequestHandler<GetSubcategoryByNameQuery, ProductSubcategoryDetailDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetSubcategoryByNameQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductSubcategoryDetailDto?> Handle(
        GetSubcategoryByNameQuery request, 
        CancellationToken cancellationToken)
    {
        return await _context.ProductSubcategories
            .Where(s => s.Name == request.Name)
            .ProjectTo<ProductSubcategoryDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
