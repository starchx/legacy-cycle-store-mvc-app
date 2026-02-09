using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProduct;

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

        product.Name = request.Name;
        product.ProductNumber = request.ProductNumber;
        product.MakeFlag = request.MakeFlag;
        product.FinishedGoodsFlag = request.FinishedGoodsFlag;
        product.Color = request.Color;
        product.SafetyStockLevel = request.SafetyStockLevel;
        product.ReorderPoint = request.ReorderPoint;
        product.StandardCost = request.StandardCost;
        product.ListPrice = request.ListPrice;
        product.Size = request.Size;
        product.Weight = request.Weight;
        product.DaysToManufacture = request.DaysToManufacture;
        product.ProductLine = request.ProductLine;
        product.Class = request.Class;
        product.Style = request.Style;
        product.ProductSubcategoryId = request.ProductSubcategoryId;
        product.SellStartDate = request.SellStartDate;
        product.SellEndDate = request.SellEndDate;
        product.ModifiedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
