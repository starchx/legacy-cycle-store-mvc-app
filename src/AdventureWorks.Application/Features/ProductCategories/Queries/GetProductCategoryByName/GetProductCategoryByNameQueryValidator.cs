using FluentValidation;

namespace AdventureWorks.Application.Features.ProductCategories.Queries.GetProductCategoryByName;

public class GetProductCategoryByNameQueryValidator : AbstractValidator<GetProductCategoryByNameQuery>
{
    public GetProductCategoryByNameQueryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Category name is required")
            .MaximumLength(50).WithMessage("Category name must not exceed 50 characters");
    }
}
