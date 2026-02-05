using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Models;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.Categories.Queries.GetSubcategoryByName;

public class GetSubcategoryByNameQueryHandler : IRequestHandler<GetSubcategoryByNameQuery, ProductSubcategoryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetSubcategoryByNameQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductSubcategoryDto> Handle(GetSubcategoryByNameQuery request, CancellationToken cancellationToken)
    {
        var subcategory = await _context.ProductSubcategories
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Name == request.Name, cancellationToken);

        if (subcategory == null)
        {
            throw new NotFoundException(nameof(ProductSubcategoryDto), request.Name);
        }

        return _mapper.Map<ProductSubcategoryDto>(subcategory);
    }
}
