using FluentValidation;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.ProductNumber)
            .NotEmpty()
            .MaximumLength(25);

        RuleFor(x => x.ListPrice)
            .GreaterThan(0);

        RuleFor(x => x.StandardCost)
            .GreaterThanOrEqualTo(0);
    }
}
