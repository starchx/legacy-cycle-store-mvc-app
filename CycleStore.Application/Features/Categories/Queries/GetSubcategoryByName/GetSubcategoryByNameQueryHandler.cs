using AutoMapper;
using AutoMapper.QueryableExtensions;
using CycleStore.Application.Common.Interfaces;
using CycleStore.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Application.Features.Categories.Queries.GetSubcategoryByName;

/// <summary>
/// Handler for GetSubcategoryByNameQuery.
/// </summary>
public class GetSubcategoryByNameQueryHandler : IRequestHandler<GetSubcategoryByNameQuery, SubcategoryDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetSubcategoryByNameQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<SubcategoryDto?> Handle(GetSubcategoryByNameQuery request, CancellationToken cancellationToken)
    {
        // Use AsNoTracking() for read-only queries to improve performance
        var subcategory = await _context.ProductSubcategories
            .AsNoTracking()
            .Where(s => s.Name == request.Name)
            .ProjectTo<SubcategoryDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);

        // Load the category name
        if (subcategory != null)
        {
            var categoryName = await _context.ProductCategories
                .AsNoTracking()
                .Where(c => c.Id == subcategory.ProductCategoryId)
                .Select(c => c.Name)
                .FirstOrDefaultAsync(cancellationToken);

            subcategory.ProductCategoryName = categoryName;
        }

        return subcategory;
    }
}
