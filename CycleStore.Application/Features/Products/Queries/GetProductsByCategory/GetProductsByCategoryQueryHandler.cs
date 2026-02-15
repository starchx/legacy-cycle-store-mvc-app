using AutoMapper;
using AutoMapper.QueryableExtensions;
using CycleStore.Application.Common.Interfaces;
using CycleStore.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Application.Features.Products.Queries.GetProductsByCategory;

/// <summary>
/// Handler for GetProductsByCategoryQuery.
/// Returns all products belonging to subcategories of the specified category.
/// </summary>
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
        // Get all subcategory IDs for the specified category
        // Use AsNoTracking() for read-only queries to improve performance
        var subcategoryIds = await _context.ProductSubcategories
            .AsNoTracking()
            .Where(s => s.ProductCategoryId == request.CategoryId)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        // Get all products in those subcategories
        var products = await _context.Products
            .AsNoTracking()
            .Where(p => p.ProductSubcategoryId.HasValue && subcategoryIds.Contains(p.ProductSubcategoryId.Value))
            .OrderBy(p => p.Name)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        // Load subcategory names
        var subcategories = await _context.ProductSubcategories
            .AsNoTracking()
            .Where(s => subcategoryIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        foreach (var product in products)
        {
            if (product.ProductSubcategoryId.HasValue && subcategories.ContainsKey(product.ProductSubcategoryId.Value))
            {
                product.ProductSubcategoryName = subcategories[product.ProductSubcategoryId.Value];
            }
        }

        return products;
    }
}
