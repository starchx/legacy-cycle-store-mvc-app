using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Domain.Entities;
using MediatR;

namespace AdventureWorks.Application.Features.Products.Commands.CreateProduct;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            ProductNumber = request.ProductNumber,
            MakeFlag = request.MakeFlag,
            FinishedGoodsFlag = request.FinishedGoodsFlag,
            Color = request.Color,
            SafetyStockLevel = request.SafetyStockLevel,
            ReorderPoint = request.ReorderPoint,
            StandardCost = request.StandardCost,
            ListPrice = request.ListPrice,
            Size = request.Size,
            ProductSubcategoryId = request.ProductSubcategoryId,
            SellStartDate = DateTime.UtcNow
        };

        product.MarkAsCreated();

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
