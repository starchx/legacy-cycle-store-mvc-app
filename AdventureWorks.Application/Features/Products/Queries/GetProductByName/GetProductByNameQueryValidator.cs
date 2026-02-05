using FluentValidation;

namespace AdventureWorks.Application.Features.Products.Queries.GetProductByName;

public class GetProductByNameQueryValidator : AbstractValidator<GetProductByNameQuery>
{
    public GetProductByNameQueryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Product name is required.");
    }
}
