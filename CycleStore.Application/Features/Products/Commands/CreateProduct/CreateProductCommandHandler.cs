using CycleStore.Application.Common.Interfaces;
using CycleStore.Domain.Entities;
using CycleStore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Application.Features.Products.Commands.CreateProduct;

/// <summary>
/// Handler for CreateProductCommand.
/// </summary>
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly ICycleStoreDbContext _context;

    public CreateProductCommandHandler(ICycleStoreDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Parse enums from strings
        ProductLine? productLine = null;
        if (!string.IsNullOrWhiteSpace(request.ProductLine) && Enum.TryParse<ProductLine>(request.ProductLine, true, out var pl))
        {
            productLine = pl;
        }

        ProductClass? productClass = null;
        if (!string.IsNullOrWhiteSpace(request.Class) && Enum.TryParse<ProductClass>(request.Class, true, out var pc))
        {
            productClass = pc;
        }

        ProductStyle? productStyle = null;
        if (!string.IsNullOrWhiteSpace(request.Style) && Enum.TryParse<ProductStyle>(request.Style, true, out var ps))
        {
            productStyle = ps;
        }

        // Generate a new ID (in a real scenario, this would be handled by the database)
        var newId = _context.Products.Any()
            ? await _context.Products.MaxAsync(p => p.Id, cancellationToken) + 1
            : 1;

        // Create the product using the domain factory method
        var product = Product.Create(
            id: newId,
            name: request.Name,
            productNumber: request.ProductNumber,
            makeFlag: request.MakeFlag,
            finishedGoodsFlag: request.FinishedGoodsFlag,
            color: request.Color,
            safetyStockLevel: request.SafetyStockLevel,
            reorderPoint: request.ReorderPoint,
            standardCost: request.StandardCost,
            listPrice: request.ListPrice,
            size: request.Size,
            sizeUnitMeasureCode: request.SizeUnitMeasureCode,
            weight: request.Weight,
            weightUnitMeasureCode: request.WeightUnitMeasureCode,
            daysToManufacture: request.DaysToManufacture,
            productLine: productLine,
            productClass: productClass,
            style: productStyle,
            productSubcategoryId: request.ProductSubcategoryId,
            productModelId: request.ProductModelId,
            sellStartDate: request.SellStartDate,
            sellEndDate: request.SellEndDate);

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
