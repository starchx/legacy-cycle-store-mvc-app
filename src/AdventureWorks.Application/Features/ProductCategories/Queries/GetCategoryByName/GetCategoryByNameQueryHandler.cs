using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Features.ProductCategories.Queries.Common;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetCategoryByName;

public class GetCategoryByNameQueryHandler 
    : IRequestHandler<GetCategoryByNameQuery, ProductCategoryDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetCategoryByNameQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductCategoryDto?> Handle(
        GetCategoryByNameQuery request, 
        CancellationToken cancellationToken)
    {
        return await _context.ProductCategories
            .Include(c => c.ProductSubcategories)
            .Where(c => c.Name == request.Name)
            .ProjectTo<ProductCategoryDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
