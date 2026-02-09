# Developer Guide

## Adding New Features to AdventureWorks

This guide explains how to add new features following Clean Architecture patterns.

## Step-by-Step: Adding a New Feature

### Example: Adding "Update Product Price" Feature

#### 1. Define the Command (Application Layer)

Create `src/AdventureWorks.Application/Features/Products/Commands/UpdateProductPrice/UpdateProductPriceCommand.cs`:

```csharp
using MediatR;

namespace AdventureWorks.Application.Features.Products.Commands.UpdateProductPrice;

public record UpdateProductPriceCommand(int ProductId, decimal NewPrice) : IRequest;
```

#### 2. Create the Command Handler

Create `UpdateProductPriceCommandHandler.cs`:

```csharp
using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Exceptions;
using MediatR;

public class UpdateProductPriceCommandHandler : IRequestHandler<UpdateProductPriceCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductPriceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateProductPriceCommand request, CancellationToken cancellationToken)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == request.ProductId);
        
        if (product == null)
        {
            throw new NotFoundException(nameof(Product), request.ProductId);
        }

        product.UpdatePrice(request.NewPrice);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
```

#### 3. Add Validation

Create `UpdateProductPriceCommandValidator.cs`:

```csharp
using FluentValidation;

public class UpdateProductPriceCommandValidator : AbstractValidator<UpdateProductPriceCommand>
{
    public UpdateProductPriceCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Product ID must be greater than 0");

        RuleFor(x => x.NewPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative");
    }
}
```

#### 4. Add API Endpoint (Web Layer)

Update `src/AdventureWorks.Web/Endpoints/Products.cs`:

```csharp
group.MapPut("/{id}/price", async (int id, decimal newPrice, ISender sender) =>
{
    if (id <= 0)
        return Results.BadRequest();

    await sender.Send(new UpdateProductPriceCommand(id, newPrice));
    return Results.NoContent();
})
.WithName("UpdateProductPrice")
.Produces(204)
.Produces(400)
.Produces(404);
```

#### 5. Add Tests

Create `tests/AdventureWorks.Application.UnitTests/Features/Products/UpdateProductPriceCommandHandlerTests.cs`:

```csharp
using AdventureWorks.Domain.Entities;
using FluentAssertions;
using Moq;
using Xunit;

public class UpdateProductPriceCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldUpdateProductPrice()
    {
        // Arrange
        var mockContext = new Mock<IApplicationDbContext>();
        var product = Product.Create("Test", "TP-001", 10m, 20m, 100, 50, DateTime.UtcNow);
        
        // Mock setup...
        
        var handler = new UpdateProductPriceCommandHandler(mockContext.Object);
        var command = new UpdateProductPriceCommand(1, 25m);

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        product.ListPrice.Should().Be(25m);
    }
}
```

## Common Patterns

### Querying with Projection

Always project to DTOs for optimal performance:

```csharp
return await _context.Products
    .Where(p => p.IsActive)
    .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
    .ToList();
```

### Handling Not Found

```csharp
var entity = await _context.Entities.FirstOrDefault(e => e.Id == id);
if (entity == null)
{
    throw new NotFoundException(nameof(Entity), id);
}
```

### Domain Validation

Add validation in domain entities:

```csharp
public void UpdatePrice(decimal newPrice)
{
    if (newPrice < 0)
        throw new ArgumentException("Price cannot be negative");
    
    ListPrice = newPrice;
    ModifiedDate = DateTime.UtcNow;
}
```

### FluentValidation Rules

Common validation patterns:

```csharp
RuleFor(x => x.Name)
    .NotEmpty().WithMessage("Name is required")
    .MaximumLength(50).WithMessage("Name too long");

RuleFor(x => x.Email)
    .NotEmpty()
    .EmailAddress();

RuleFor(x => x.Price)
    .GreaterThan(0).When(x => x.IsActive);
```

## Code Organization

### Feature Folders

Organize by feature, not by technical layer:

```
Features/
├── Products/
│   ├── Commands/
│   │   ├── CreateProduct/
│   │   │   ├── CreateProductCommand.cs
│   │   │   ├── CreateProductCommandHandler.cs
│   │   │   └── CreateProductCommandValidator.cs
│   │   └── UpdateProduct/
│   └── Queries/
│       ├── GetProducts/
│       └── GetProductById/
└── ProductCategories/
```

### Naming Conventions

- **Commands**: `{Verb}{Entity}Command` (e.g., `CreateProductCommand`)
- **Queries**: `Get{Entity}By{Criteria}Query` (e.g., `GetProductByIdQuery`)
- **Handlers**: `{Request}Handler` (e.g., `CreateProductCommandHandler`)
- **Validators**: `{Request}Validator` (e.g., `CreateProductCommandValidator`)

## Debugging Tips

1. **Enable detailed logging** in appsettings.Development.json:
   ```json
   {
     "Logging": {
       "LogLevel": {
         "Default": "Debug",
         "AdventureWorks": "Trace"
       }
     }
   }
   ```

2. **Check pipeline behavior logs**: All requests are logged by LoggingBehaviour

3. **Validation errors**: ValidationBehaviour throws ValidationException with detailed error information

4. **Performance issues**: PerformanceBehaviour logs warnings for operations > 500ms

## Best Practices

1. **Keep Domain Pure**: No infrastructure dependencies in Domain layer
2. **Use DTOs**: Never expose domain entities through APIs
3. **Validate Early**: Use FluentValidation for all commands and queries
4. **Test Each Layer**: Unit tests for Domain/Application, integration tests for Infrastructure
5. **Small Handlers**: Keep handlers focused on single responsibility
6. **Async All The Way**: Use async/await throughout the stack
7. **Domain Events**: Use for decoupling and side effects
8. **Immutable Commands/Queries**: Use records for requests

## Common Issues and Solutions

### Issue: Circular Dependencies
**Solution**: Ensure dependency flow is always inward (Web → Infrastructure → Application → Domain)

### Issue: EF Core Tracking Issues
**Solution**: Use `.AsNoTracking()` for read-only queries, or ensure proper tracking for updates

### Issue: Validation Not Running
**Solution**: Ensure validator is in same assembly and ValidationBehaviour is registered

### Issue: AutoMapper Configuration Errors
**Solution**: Verify mappings in MappingProfile.cs and run `ValidateConfiguration()` in tests

## Resources

- [MediatR Documentation](https://github.com/jbogard/MediatR)
- [FluentValidation Documentation](https://docs.fluentvalidation.net/)
- [EF Core Documentation](https://docs.microsoft.com/ef/core/)
- [Minimal APIs](https://docs.microsoft.com/aspnet/core/fundamentals/minimal-apis)
