using CycleStore.Application.Common.Exceptions;
using CycleStore.Application.Common.Interfaces;
using CycleStore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Application.Features.Products.Commands.UpdateProduct;

/// <summary>
/// Handler for UpdateProductCommand.
/// </summary>
public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Unit>
{
    private readonly ICycleStoreDbContext _context;

    public UpdateProductCommandHandler(ICycleStoreDbContext context)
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

        // Update using domain methods to maintain invariants
        product.UpdateName(request.Name);
        product.UpdateColor(request.Color);
        product.UpdateInventoryLevels(request.SafetyStockLevel, request.ReorderPoint);
        product.UpdatePrice(request.StandardCost, request.ListPrice);
        product.UpdateDimensions(request.Size, request.SizeUnitMeasureCode, request.Weight, request.WeightUnitMeasureCode);
        product.AssignToSubcategory(request.ProductSubcategoryId);
        product.AssignProductModel(request.ProductModelId);
        product.UpdateSellDates(request.SellStartDate, request.SellEndDate);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
