using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Features.ProductCategories.Queries.Common;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetMainCategories;

public class GetMainCategoriesQueryHandler 
    : IRequestHandler<GetMainCategoriesQuery, List<ProductCategoryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetMainCategoriesQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ProductCategoryDto>> Handle(
        GetMainCategoriesQuery request, 
        CancellationToken cancellationToken)
    {
        return await _context.ProductCategories
            .Include(c => c.ProductSubcategories)
            .OrderBy(c => c.Name)
            .ProjectTo<ProductCategoryDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
