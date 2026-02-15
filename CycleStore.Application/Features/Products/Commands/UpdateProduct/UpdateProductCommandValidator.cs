using CycleStore.Application.Common.Interfaces;
using CycleStore.Domain.Constants;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Application.Features.Products.Commands.UpdateProduct;

/// <summary>
/// Validator for UpdateProductCommand.
/// </summary>
public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Id)
            .GreaterThan(0).WithMessage("Product ID must be a positive number.")
            .MustAsync(ProductExists).WithMessage("The specified product does not exist.");

        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(ValidationConstants.Product.MaxNameLength)
                .WithMessage($"Product name must not exceed {ValidationConstants.Product.MaxNameLength} characters.")
            .MustAsync(BeUniqueNameForProduct).WithMessage("The specified product name already exists.");

        RuleFor(v => v.SafetyStockLevel)
            .GreaterThanOrEqualTo(ValidationConstants.Product.MinSafetyStockLevel)
                .WithMessage($"Safety stock level must be at least {ValidationConstants.Product.MinSafetyStockLevel}.")
            .LessThanOrEqualTo(ValidationConstants.Product.MaxSafetyStockLevel)
                .WithMessage($"Safety stock level cannot exceed {ValidationConstants.Product.MaxSafetyStockLevel}.");

        RuleFor(v => v.ReorderPoint)
            .GreaterThanOrEqualTo(ValidationConstants.Product.MinReorderPoint)
                .WithMessage($"Reorder point must be at least {ValidationConstants.Product.MinReorderPoint}.")
            .LessThanOrEqualTo(ValidationConstants.Product.MaxReorderPoint)
                .WithMessage($"Reorder point cannot exceed {ValidationConstants.Product.MaxReorderPoint}.")
            .GreaterThanOrEqualTo(v => v.SafetyStockLevel)
                .WithMessage("Reorder point should be at least equal to safety stock level.");

        RuleFor(v => v.StandardCost)
            .GreaterThanOrEqualTo(ValidationConstants.Product.MinStandardCost)
                .WithMessage($"Standard cost must be at least {ValidationConstants.Product.MinStandardCost}.")
            .LessThanOrEqualTo(ValidationConstants.Product.MaxPrice)
                .WithMessage($"Standard cost cannot exceed {ValidationConstants.Product.MaxPrice}.");

        RuleFor(v => v.ListPrice)
            .GreaterThanOrEqualTo(ValidationConstants.Product.MinPrice)
                .WithMessage($"List price must be at least {ValidationConstants.Product.MinPrice}.")
            .LessThanOrEqualTo(ValidationConstants.Product.MaxPrice)
                .WithMessage($"List price cannot exceed {ValidationConstants.Product.MaxPrice}.");

        RuleFor(v => v)
            .Must(v => v.ListPrice >= v.StandardCost * (1 + BusinessRuleConstants.Product.MinimumMarkupPercentage))
                .WithMessage($"List price must be at least {BusinessRuleConstants.Product.MinimumMarkupPercentage * 100}% above standard cost.");

        RuleFor(v => v.Color)
            .MaximumLength(ValidationConstants.Product.MaxColorLength)
                .WithMessage($"Color description cannot exceed {ValidationConstants.Product.MaxColorLength} characters.")
            .When(v => !string.IsNullOrWhiteSpace(v.Color));

        RuleFor(v => v.SellEndDate)
            .GreaterThan(v => v.SellStartDate)
                .WithMessage("Sell end date must be after sell start date.")
            .When(v => v.SellEndDate.HasValue);

        RuleFor(v => v.ProductSubcategoryId)
            .MustAsync(SubcategoryExists)
                .WithMessage("The specified product subcategory does not exist.")
            .When(v => v.ProductSubcategoryId.HasValue);

        // Size validation
        RuleFor(v => v.Size)
            .MaximumLength(ValidationConstants.Product.MaxSizeLength)
                .WithMessage($"Size cannot exceed {ValidationConstants.Product.MaxSizeLength} characters.")
            .When(v => !string.IsNullOrWhiteSpace(v.Size));

        RuleFor(v => v.SizeUnitMeasureCode)
            .NotEmpty()
                .WithMessage("Size unit measure code is required when size is specified.")
            .MaximumLength(ValidationConstants.Product.MaxUnitMeasureCodeLength)
                .WithMessage($"Size unit measure code cannot exceed {ValidationConstants.Product.MaxUnitMeasureCodeLength} characters.")
            .When(v => !string.IsNullOrWhiteSpace(v.Size));

        // Weight validation
        RuleFor(v => v.Weight)
            .GreaterThan(ValidationConstants.Product.MinWeight)
                .WithMessage($"Weight must be greater than {ValidationConstants.Product.MinWeight}.")
            .LessThanOrEqualTo(ValidationConstants.Product.MaxWeight)
                .WithMessage($"Weight cannot exceed {ValidationConstants.Product.MaxWeight}.")
            .When(v => v.Weight.HasValue);

        RuleFor(v => v.WeightUnitMeasureCode)
            .NotEmpty()
                .WithMessage("Weight unit measure code is required when weight is specified.")
            .MaximumLength(ValidationConstants.Product.MaxUnitMeasureCodeLength)
                .WithMessage($"Weight unit measure code cannot exceed {ValidationConstants.Product.MaxUnitMeasureCodeLength} characters.")
            .When(v => v.Weight.HasValue);
    }

    private async Task<bool> ProductExists(int id, CancellationToken cancellationToken)
    {
        return await _context.Products
            .AnyAsync(p => p.Id == id, cancellationToken);
    }

    private async Task<bool> BeUniqueNameForProduct(UpdateProductCommand command, string name, CancellationToken cancellationToken)
    {
        return !await _context.Products
            .AnyAsync(p => p.Name == name && p.Id != command.Id, cancellationToken);
    }

    private async Task<bool> SubcategoryExists(int? subcategoryId, CancellationToken cancellationToken)
    {
        if (!subcategoryId.HasValue)
            return true;

        return await _context.ProductSubcategories
            .AnyAsync(s => s.Id == subcategoryId.Value, cancellationToken);
    }
}
