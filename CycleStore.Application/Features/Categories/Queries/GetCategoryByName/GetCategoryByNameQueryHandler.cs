using AutoMapper;
using AutoMapper.QueryableExtensions;
using CycleStore.Application.Common.Interfaces;
using CycleStore.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Application.Features.Categories.Queries.GetCategoryByName;

/// <summary>
/// Handler for GetCategoryByNameQuery.
/// </summary>
public class GetCategoryByNameQueryHandler : IRequestHandler<GetCategoryByNameQuery, CategoryDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetCategoryByNameQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<CategoryDto?> Handle(GetCategoryByNameQuery request, CancellationToken cancellationToken)
    {
        // Use AsNoTracking() for read-only queries to improve performance
        return await _context.ProductCategories
            .AsNoTracking()
            .Where(c => c.Name == request.Name)
            .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
