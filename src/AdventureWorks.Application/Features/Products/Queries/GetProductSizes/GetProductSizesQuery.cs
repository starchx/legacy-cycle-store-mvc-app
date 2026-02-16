using AdventureWorks.Application.Common.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductSizes;

public record GetProductSizesQuery(int SubcategoryId) : IRequest<List<string>>;

public class GetProductSizesQueryValidator : AbstractValidator<GetProductSizesQuery>
{
    public GetProductSizesQueryValidator()
    {
        RuleFor(v => v.SubcategoryId)
            .GreaterThan(0).WithMessage("SubcategoryId must be greater than 0.");
    }
}

public class GetProductSizesQueryHandler : IRequestHandler<GetProductSizesQuery, List<string>>
{
    private readonly IApplicationDbContext _context;

    public GetProductSizesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<string>> Handle(GetProductSizesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .Where(p => p.ProductSubcategoryID == request.SubcategoryId && p.Size != null)
            .Select(p => p.Size!)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync(cancellationToken);
    }
}
