using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand : IRequest<Unit>
{
    public int Id { get; init; }
    public string Name { get; init; } = null!;
    public string ProductNumber { get; init; } = null!;
    public decimal StandardCost { get; init; }
    public decimal ListPrice { get; init; }
    public short SafetyStockLevel { get; init; }
    public short ReorderPoint { get; init; }
    public string? Color { get; init; }
    public string? Size { get; init; }
    public string? SizeUnitMeasureCode { get; init; }
    public decimal? Weight { get; init; }
    public string? WeightUnitMeasureCode { get; init; }
}

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(v => v.Id)
            .GreaterThan(0).WithMessage("Id must be greater than 0.");

        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

        RuleFor(v => v.ProductNumber)
            .NotEmpty().WithMessage("ProductNumber is required.")
            .MaximumLength(25).WithMessage("ProductNumber must not exceed 25 characters.");

        RuleFor(v => v.StandardCost)
            .GreaterThanOrEqualTo(0).WithMessage("StandardCost cannot be negative.");

        RuleFor(v => v.ListPrice)
            .GreaterThanOrEqualTo(0).WithMessage("ListPrice cannot be negative.");

        RuleFor(v => v.SafetyStockLevel)
            .GreaterThanOrEqualTo((short)0).WithMessage("SafetyStockLevel cannot be negative.");

        RuleFor(v => v.ReorderPoint)
            .GreaterThanOrEqualTo((short)0).WithMessage("ReorderPoint cannot be negative.");

        RuleFor(v => v.Weight)
            .GreaterThanOrEqualTo(0).When(v => v.Weight.HasValue)
            .WithMessage("Weight cannot be negative.");
    }
}

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product == null)
        {
            throw new NotFoundException(nameof(Product), request.Id);
        }

        // Update basic info
        product.UpdateBasicInfo(request.Name, request.ProductNumber);

        // Update pricing
        product.UpdatePricing(request.StandardCost, request.ListPrice);

        // Update inventory levels
        product.UpdateInventoryLevels(request.SafetyStockLevel, request.ReorderPoint);

        // Update optional properties
        product.SetColor(request.Color);
        product.SetSize(request.Size, request.SizeUnitMeasureCode);
        product.SetWeight(request.Weight, request.WeightUnitMeasureCode);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
