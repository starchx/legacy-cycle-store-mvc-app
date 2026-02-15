using AutoMapper;
using AutoMapper.QueryableExtensions;
using CycleStore.Application.Common.Interfaces;
using CycleStore.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Application.Features.Products.Queries.GetProductById;

/// <summary>
/// Handler for GetProductByIdQuery.
/// </summary>
public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetProductByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        // Use AsNoTracking() for read-only queries to improve performance
        var product = await _context.Products
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);

        // Optionally load subcategory name
        if (product?.ProductSubcategoryId != null)
        {
            var subcategory = await _context.ProductSubcategories
                .AsNoTracking()
                .Where(s => s.Id == product.ProductSubcategoryId)
                .Select(s => s.Name)
                .FirstOrDefaultAsync(cancellationToken);

            product.ProductSubcategoryName = subcategory;
        }

        return product;
    }
}
