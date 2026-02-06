using FluentValidation;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetMainCategories;

public class GetMainCategoriesQueryValidator : AbstractValidator<GetMainCategoriesQuery>
{
    public GetMainCategoriesQueryValidator()
    {
        // No specific validation needed for this query as it has no parameters
        // This validator is present to satisfy the requirement that all queries must have validators
    }
}
