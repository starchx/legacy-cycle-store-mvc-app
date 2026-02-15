using AutoMapper;
using AutoMapper.QueryableExtensions;
using CycleStore.Application.Common.Interfaces;
using CycleStore.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Application.Features.Products.Queries.GetProductsList;

/// <summary>
/// Handler for GetProductsListQuery.
/// Returns a paginated list of products with optional filtering.
/// </summary>
public class GetProductsListQueryHandler : IRequestHandler<GetProductsListQuery, PaginatedList<ProductDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetProductsListQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<ProductDto>> Handle(GetProductsListQuery request, CancellationToken cancellationToken)
    {
        // Use AsNoTracking() for read-only queries to improve performance
        var query = _context.Products
            .AsNoTracking()
            .AsQueryable();

        // Filter by active status
        if (request.ActiveOnly)
        {
            var now = DateTime.UtcNow;
            query = query.Where(p => !p.DiscontinuedDate.HasValue
                                  && p.SellStartDate <= now
                                  && (!p.SellEndDate.HasValue || p.SellEndDate.Value >= now));
        }

        // Filter by subcategory
        if (request.SubcategoryId.HasValue)
        {
            query = query.Where(p => p.ProductSubcategoryId == request.SubcategoryId.Value);
        }

        // Filter by search term
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(searchTerm)
                                  || p.ProductNumber.Value.ToLower().Contains(searchTerm));
        }

        // Order by name
        query = query.OrderBy(p => p.Name);

        // Project to DTO and paginate
        var paginatedProducts = await query
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var totalCount = await query.CountAsync(cancellationToken);

        // Load subcategory names
        var subcategoryIds = paginatedProducts
            .Where(p => p.ProductSubcategoryId.HasValue)
            .Select(p => p.ProductSubcategoryId!.Value)
            .Distinct()
            .ToList();

        if (subcategoryIds.Any())
        {
            var subcategories = await _context.ProductSubcategories
                .AsNoTracking()
                .Where(s => subcategoryIds.Contains(s.Id))
                .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

            foreach (var product in paginatedProducts)
            {
                if (product.ProductSubcategoryId.HasValue && subcategories.ContainsKey(product.ProductSubcategoryId.Value))
                {
                    product.ProductSubcategoryName = subcategories[product.ProductSubcategoryId.Value];
                }
            }
        }

        return new PaginatedList<ProductDto>(paginatedProducts, totalCount, request.PageNumber, request.PageSize);
    }
}
