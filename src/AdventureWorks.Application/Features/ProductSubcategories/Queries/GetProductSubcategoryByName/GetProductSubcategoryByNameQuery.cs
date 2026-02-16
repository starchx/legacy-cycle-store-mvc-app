using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.ProductSubcategories.Queries.GetProductSubcategoryByName;

public record GetProductSubcategoryByNameQuery(string Name) : IRequest<ProductSubcategoryDto?>;

public class GetProductSubcategoryByNameQueryValidator : AbstractValidator<GetProductSubcategoryByNameQuery>
{
    public GetProductSubcategoryByNameQueryValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");
    }
}

public class GetProductSubcategoryByNameQueryHandler : IRequestHandler<GetProductSubcategoryByNameQuery, ProductSubcategoryDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetProductSubcategoryByNameQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductSubcategoryDto?> Handle(GetProductSubcategoryByNameQuery request, CancellationToken cancellationToken)
    {
        return await _context.ProductSubcategories
            .Where(s => s.Name == request.Name)
            .ProjectTo<ProductSubcategoryDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
