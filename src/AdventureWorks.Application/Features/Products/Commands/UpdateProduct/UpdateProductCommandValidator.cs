using FluentValidation;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Product ID must be greater than 0.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(50).WithMessage("Product name must not exceed 50 characters.");

        RuleFor(x => x.ProductNumber)
            .NotEmpty().WithMessage("Product number is required.")
            .MaximumLength(25).WithMessage("Product number must not exceed 25 characters.");

        RuleFor(x => x.SafetyStockLevel)
            .GreaterThan((short)0).WithMessage("Safety stock level must be greater than 0.");

        RuleFor(x => x.ReorderPoint)
            .GreaterThan((short)0).WithMessage("Reorder point must be greater than 0.");

        RuleFor(x => x.StandardCost)
            .GreaterThanOrEqualTo(0).WithMessage("Standard cost must be greater than or equal to 0.");

        RuleFor(x => x.ListPrice)
            .GreaterThanOrEqualTo(0).WithMessage("List price must be greater than or equal to 0.");

        RuleFor(x => x.DaysToManufacture)
            .GreaterThanOrEqualTo(0).WithMessage("Days to manufacture must be greater than or equal to 0.");

        RuleFor(x => x.SellStartDate)
            .NotEmpty().WithMessage("Sell start date is required.");

        RuleFor(x => x.SellEndDate)
            .GreaterThan(x => x.SellStartDate)
            .When(x => x.SellEndDate.HasValue)
            .WithMessage("Sell end date must be after sell start date.");

        RuleFor(x => x.Color)
            .MaximumLength(15).When(x => !string.IsNullOrEmpty(x.Color))
            .WithMessage("Color must not exceed 15 characters.");

        RuleFor(x => x.Size)
            .MaximumLength(5).When(x => !string.IsNullOrEmpty(x.Size))
            .WithMessage("Size must not exceed 5 characters.");

        RuleFor(x => x.ProductLine)
            .MaximumLength(2).When(x => !string.IsNullOrEmpty(x.ProductLine))
            .WithMessage("Product line must not exceed 2 characters.");

        RuleFor(x => x.Class)
            .MaximumLength(2).When(x => !string.IsNullOrEmpty(x.Class))
            .WithMessage("Class must not exceed 2 characters.");

        RuleFor(x => x.Style)
            .MaximumLength(2).When(x => !string.IsNullOrEmpty(x.Style))
            .WithMessage("Style must not exceed 2 characters.");
    }
}
