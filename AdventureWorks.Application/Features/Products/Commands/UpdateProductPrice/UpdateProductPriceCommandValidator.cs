using FluentValidation;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProductPrice;

public class UpdateProductPriceCommandValidator : AbstractValidator<UpdateProductPriceCommand>
{
    public UpdateProductPriceCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Product ID must be greater than zero.");

        RuleFor(x => x.ListPrice)
            .GreaterThanOrEqualTo(0).WithMessage("List price cannot be negative.");

        RuleFor(x => x.StandardCost)
            .GreaterThanOrEqualTo(0).WithMessage("Standard cost cannot be negative.");
    }
}
