using FluentValidation;

namespace AdventureWorks.Application.Features.Products.Commands.CreateProduct;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Product name is required.")
            .MaximumLength(50)
            .WithMessage("Product name must not exceed 50 characters.");

        RuleFor(x => x.ProductNumber)
            .NotEmpty()
            .WithMessage("Product number is required.")
            .MaximumLength(25)
            .WithMessage("Product number must not exceed 25 characters.");

        RuleFor(x => x.ListPrice)
            .GreaterThan(0)
            .WithMessage("List price must be greater than zero.");

        RuleFor(x => x.StandardCost)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Standard cost must be zero or positive.");

        RuleFor(x => x.SafetyStockLevel)
            .GreaterThan((short)0)
            .WithMessage("Safety stock level must be greater than zero.");

        RuleFor(x => x.ReorderPoint)
            .GreaterThan((short)0)
            .WithMessage("Reorder point must be greater than zero.");
    }
}
