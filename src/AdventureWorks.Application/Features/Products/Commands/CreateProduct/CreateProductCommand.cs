using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Models;
using AdventureWorks.Domain.Entities;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace AdventureWorks.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand : IRequest<ProductDto>
{
    public string Name { get; init; } = null!;
    public string ProductNumber { get; init; } = null!;
    public bool MakeFlag { get; init; }
    public bool FinishedGoodsFlag { get; init; }
    public string? Color { get; init; }
    public short SafetyStockLevel { get; init; }
    public short ReorderPoint { get; init; }
    public decimal StandardCost { get; init; }
    public decimal ListPrice { get; init; }
    public string? Size { get; init; }
    public string? SizeUnitMeasureCode { get; init; }
    public string? WeightUnitMeasureCode { get; init; }
    public decimal? Weight { get; init; }
    public int DaysToManufacture { get; init; }
    public string? ProductLine { get; init; }
    public string? Class { get; init; }
    public string? Style { get; init; }
    public int? ProductSubcategoryID { get; init; }
    public int? ProductModelID { get; init; }
    public DateTime SellStartDate { get; init; }
    public DateTime? SellEndDate { get; init; }
}

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

        RuleFor(v => v.ProductNumber)
            .NotEmpty().WithMessage("ProductNumber is required.")
            .MaximumLength(25).WithMessage("ProductNumber must not exceed 25 characters.");

        RuleFor(v => v.SafetyStockLevel)
            .GreaterThanOrEqualTo((short)0).WithMessage("SafetyStockLevel cannot be negative.");

        RuleFor(v => v.ReorderPoint)
            .GreaterThanOrEqualTo((short)0).WithMessage("ReorderPoint cannot be negative.");

        RuleFor(v => v.StandardCost)
            .GreaterThanOrEqualTo(0).WithMessage("StandardCost cannot be negative.");

        RuleFor(v => v.ListPrice)
            .GreaterThanOrEqualTo(0).WithMessage("ListPrice cannot be negative.");

        RuleFor(v => v.DaysToManufacture)
            .GreaterThanOrEqualTo(0).WithMessage("DaysToManufacture cannot be negative.");

        RuleFor(v => v.Weight)
            .GreaterThanOrEqualTo(0).When(v => v.Weight.HasValue)
            .WithMessage("Weight cannot be negative.");

        RuleFor(v => v.SellStartDate)
            .NotEmpty().WithMessage("SellStartDate is required.");

        RuleFor(v => v.SellEndDate)
            .GreaterThan(v => v.SellStartDate)
            .When(v => v.SellEndDate.HasValue)
            .WithMessage("SellEndDate must be after SellStartDate.");
    }
}

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateProductCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product(
            request.Name,
            request.ProductNumber,
            request.MakeFlag,
            request.FinishedGoodsFlag,
            request.SafetyStockLevel,
            request.ReorderPoint,
            request.StandardCost,
            request.ListPrice,
            request.DaysToManufacture,
            request.SellStartDate
        );

        // Set optional properties
        if (!string.IsNullOrEmpty(request.Color))
        {
            product.SetColor(request.Color);
        }

        if (!string.IsNullOrEmpty(request.Size))
        {
            product.SetSize(request.Size, request.SizeUnitMeasureCode);
        }

        if (request.Weight.HasValue)
        {
            product.SetWeight(request.Weight, request.WeightUnitMeasureCode);
        }

        if (request.ProductSubcategoryID.HasValue)
        {
            product.SetProductSubcategory(request.ProductSubcategoryID);
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductDto>(product);
    }
}
