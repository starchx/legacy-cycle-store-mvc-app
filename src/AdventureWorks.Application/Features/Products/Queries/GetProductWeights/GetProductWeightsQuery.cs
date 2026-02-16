using AdventureWorks.Application.Common.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductWeights;

public record GetProductWeightsQuery(int SubcategoryId) : IRequest<List<decimal>>;

public class GetProductWeightsQueryValidator : AbstractValidator<GetProductWeightsQuery>
{
    public GetProductWeightsQueryValidator()
    {
        RuleFor(v => v.SubcategoryId)
            .GreaterThan(0).WithMessage("SubcategoryId must be greater than 0.");
    }
}

public class GetProductWeightsQueryHandler : IRequestHandler<GetProductWeightsQuery, List<decimal>>
{
    private readonly IApplicationDbContext _context;

    public GetProductWeightsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<decimal>> Handle(GetProductWeightsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .Where(p => p.ProductSubcategoryID == request.SubcategoryId && p.Weight != null)
            .Select(p => p.Weight!.Value)
            .Distinct()
            .OrderBy(w => w)
            .ToListAsync(cancellationToken);
    }
}
