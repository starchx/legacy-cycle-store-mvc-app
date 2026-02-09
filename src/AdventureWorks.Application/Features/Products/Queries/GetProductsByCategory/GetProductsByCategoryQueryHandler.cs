using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductsByCategory;

public class GetProductsByCategoryQueryHandler : IRequestHandler<GetProductsByCategoryQuery, List<ProductDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetProductsByCategoryQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ProductDto>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var subcategoryIds = _context.ProductSubcategories
            .Where(ps => ps.ProductCategoryID == request.CategoryId)
            .Select(ps => ps.Id)
            .ToList();

        return await Task.FromResult(_context.Products
            .Where(p => p.ProductSubcategoryID.HasValue && subcategoryIds.Contains(p.ProductSubcategoryID.Value))
            .OrderBy(p => p.Name)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .ToList());
    }
}
