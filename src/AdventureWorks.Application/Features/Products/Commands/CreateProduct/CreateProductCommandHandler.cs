using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Domain.Entities;
using AdventureWorks.Domain.Events;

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
            Weight = request.Weight,
            DaysToManufacture = request.DaysToManufacture,
            ProductLine = request.ProductLine,
            Class = request.Class,
            Style = request.Style,
            ProductSubcategoryId = request.ProductSubcategoryId,
            SellStartDate = request.SellStartDate,
            SellEndDate = request.SellEndDate,
            RowGuid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow,
            CreatedDate = DateTime.UtcNow
        };

        // Add domain event
        product.AddDomainEvent(new ProductCreatedEvent(product.Id, product.Name, product.CreatedDate));

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
