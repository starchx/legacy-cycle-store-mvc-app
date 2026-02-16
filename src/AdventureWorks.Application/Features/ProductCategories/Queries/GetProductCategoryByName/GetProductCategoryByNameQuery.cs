using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetProductCategoryByName;

public record GetProductCategoryByNameQuery(string Name) : IRequest<ProductCategoryDto?>;

public class GetProductCategoryByNameQueryValidator : AbstractValidator<GetProductCategoryByNameQuery>
{
    public GetProductCategoryByNameQueryValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");
    }
}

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
        return await _context.ProductCategories
            .Where(c => c.Name == request.Name)
            .ProjectTo<ProductCategoryDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
