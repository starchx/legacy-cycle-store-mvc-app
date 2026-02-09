using FluentValidation;

namespace AdventureWorks.Application.Features.ProductSubcategories.Queries.GetSubcategoryByName;

public class GetSubcategoryByNameQueryValidator : AbstractValidator<GetSubcategoryByNameQuery>
{
    public GetSubcategoryByNameQueryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Subcategory name is required.")
            .MaximumLength(50).WithMessage("Subcategory name must not exceed 50 characters.");
    }
}
