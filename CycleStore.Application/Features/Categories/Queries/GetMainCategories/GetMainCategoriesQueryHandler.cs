using AutoMapper;
using AutoMapper.QueryableExtensions;
using CycleStore.Application.Common.Interfaces;
using CycleStore.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Application.Features.Categories.Queries.GetMainCategories;

/// <summary>
/// Handler for GetMainCategoriesQuery.
/// Returns all product categories ordered by name.
/// </summary>
public class GetMainCategoriesQueryHandler : IRequestHandler<GetMainCategoriesQuery, List<CategoryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetMainCategoriesQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<CategoryDto>> Handle(GetMainCategoriesQuery request, CancellationToken cancellationToken)
    {
        // Use AsNoTracking() for read-only queries to improve performance
        return await _context.ProductCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
