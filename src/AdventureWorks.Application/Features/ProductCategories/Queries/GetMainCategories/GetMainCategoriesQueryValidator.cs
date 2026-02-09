using FluentValidation;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetMainCategories;

public class GetMainCategoriesQueryValidator : AbstractValidator<GetMainCategoriesQuery>
{
    public GetMainCategoriesQueryValidator()
    {
        // No validation rules needed for this query as it has no parameters
        // This validator exists to maintain consistency in the codebase
    }
}
