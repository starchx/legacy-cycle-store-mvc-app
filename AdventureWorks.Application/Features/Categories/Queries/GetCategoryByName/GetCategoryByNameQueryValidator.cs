using FluentValidation;

namespace AdventureWorks.Application.Features.Categories.Queries.GetCategoryByName;

public class GetCategoryByNameQueryValidator : AbstractValidator<GetCategoryByNameQuery>
{
    public GetCategoryByNameQueryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Category name is required.")
            .MinimumLength(2)
            .WithMessage("Category name must be at least 2 characters.");
    }
}
