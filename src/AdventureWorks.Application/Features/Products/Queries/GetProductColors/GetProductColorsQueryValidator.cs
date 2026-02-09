using FluentValidation;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductColors;

public class GetProductColorsQueryValidator : AbstractValidator<GetProductColorsQuery>
{
    public GetProductColorsQueryValidator()
    {
        // No validation rules needed for this query as it has no parameters
        // This validator is provided for consistency and can be extended if needed
    }
}
