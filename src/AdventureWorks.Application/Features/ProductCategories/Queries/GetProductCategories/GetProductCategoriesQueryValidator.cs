using FluentValidation;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetProductCategories;

public class GetProductCategoriesQueryValidator : AbstractValidator<GetProductCategoriesQuery>
{
    public GetProductCategoriesQueryValidator()
    {
        // No validation rules needed for this query as it has no parameters
        // This validator is provided for consistency and can be extended if needed
    }
}
