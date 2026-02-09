using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Models;
using AdventureWorks.Application.Features.Products.Queries.Common;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductsByCategory;

public class GetProductsByCategoryQueryHandler 
    : IRequestHandler<GetProductsByCategoryQuery, PaginatedList<ProductDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetProductsByCategoryQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<ProductDto>> Handle(
        GetProductsByCategoryQuery request, 
        CancellationToken cancellationToken)
    {
        return await _context.Products
            .Where(p => p.ProductSubcategoryId == request.SubcategoryId)
            .OrderBy(p => p.Name)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}

public static class QueryableExtensions
{
    public static Task<PaginatedList<T>> PaginatedListAsync<T>(
        this IQueryable<T> queryable, 
        int pageNumber, 
        int pageSize) where T : class
    {
        return PaginatedList<T>.CreateAsync(queryable, pageNumber, pageSize);
    }
}
