using AdventureWorks.Application.Common.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductColors;

public record GetProductColorsQuery(int SubcategoryId) : IRequest<List<string>>;

public class GetProductColorsQueryValidator : AbstractValidator<GetProductColorsQuery>
{
    public GetProductColorsQueryValidator()
    {
        RuleFor(v => v.SubcategoryId)
            .GreaterThan(0).WithMessage("SubcategoryId must be greater than 0.");
    }
}

public class GetProductColorsQueryHandler : IRequestHandler<GetProductColorsQuery, List<string>>
{
    private readonly IApplicationDbContext _context;

    public GetProductColorsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<string>> Handle(GetProductColorsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .Where(p => p.ProductSubcategoryID == request.SubcategoryId && p.Color != null)
            .Select(p => p.Color!)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);
    }
}
