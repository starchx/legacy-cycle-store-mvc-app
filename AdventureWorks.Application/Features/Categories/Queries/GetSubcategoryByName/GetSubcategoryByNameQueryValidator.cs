using FluentValidation;

namespace AdventureWorks.Application.Features.Categories.Queries.GetSubcategoryByName;

public class GetSubcategoryByNameQueryValidator : AbstractValidator<GetSubcategoryByNameQuery>
{
    public GetSubcategoryByNameQueryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Subcategory name is required.")
            .MinimumLength(2)
            .WithMessage("Subcategory name must be at least 2 characters.");
    }
}
