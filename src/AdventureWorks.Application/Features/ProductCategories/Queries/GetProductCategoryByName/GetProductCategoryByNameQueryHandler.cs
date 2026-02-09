using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetProductCategoryByName;

public class GetProductCategoryByNameQueryHandler : IRequestHandler<GetProductCategoryByNameQuery, ProductCategoryDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetProductCategoryByNameQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductCategoryDto?> Handle(GetProductCategoryByNameQuery request, CancellationToken cancellationToken)
    {
        return await Task.FromResult(_context.ProductCategories
            .Where(pc => pc.Name == request.Name)
            .ProjectTo<ProductCategoryDto>(_mapper.ConfigurationProvider)
            .FirstOrDefault());
    }
}
