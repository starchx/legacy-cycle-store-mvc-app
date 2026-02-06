using FluentValidation;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Product ID must be greater than zero.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(50).WithMessage("Product name must not exceed 50 characters.");

        RuleFor(x => x.ProductNumber)
            .NotEmpty().WithMessage("Product number is required.")
            .MaximumLength(25).WithMessage("Product number must not exceed 25 characters.");

        RuleFor(x => x.SafetyStockLevel)
            .GreaterThan((short)0).WithMessage("Safety stock level must be greater than zero.");

        RuleFor(x => x.ReorderPoint)
            .GreaterThan((short)0).WithMessage("Reorder point must be greater than zero.");

        RuleFor(x => x.StandardCost)
            .GreaterThanOrEqualTo(0).WithMessage("Standard cost cannot be negative.");

        RuleFor(x => x.ListPrice)
            .GreaterThanOrEqualTo(0).WithMessage("List price cannot be negative.");

        RuleFor(x => x.DaysToManufacture)
            .GreaterThanOrEqualTo(0).WithMessage("Days to manufacture cannot be negative.");

        RuleFor(x => x.SellStartDate)
            .NotEmpty().WithMessage("Sell start date is required.");

        RuleFor(x => x.SellEndDate)
            .GreaterThan(x => x.SellStartDate)
            .When(x => x.SellEndDate.HasValue)
            .WithMessage("Sell end date must be after sell start date.");
    }
}
