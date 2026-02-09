# Clean Architecture Overview

## What is Clean Architecture?

Clean Architecture is a software design philosophy that emphasizes separation of concerns and dependency inversion. The core principle is that business logic should be independent of frameworks, databases, and UI.

## Architecture Layers

```
┌─────────────────────────────────────────┐
│          Presentation (Web)             │
│  ┌─────────────────────────────────┐    │
│  │     Application Layer           │    │
│  │  ┌──────────────────────────┐   │    │
│  │  │    Domain Layer          │   │    │
│  │  │  (Business Entities)     │   │    │
│  │  └──────────────────────────┘   │    │
│  │  (Use Cases / CQRS)             │    │
│  └─────────────────────────────────┘    │
│  (API Endpoints)                        │
└─────────────────────────────────────────┘
         ↓ depends on ↓
┌─────────────────────────────────────────┐
│    Infrastructure Layer                 │
│    (Data Access / EF Core)              │
└─────────────────────────────────────────┘
```

## Dependency Rules

1. **Domain** → No dependencies (pure business logic)
2. **Application** → Depends only on Domain
3. **Infrastructure** → Depends on Application (implements interfaces)
4. **Web** → Depends on Application + Infrastructure (composition root)

## Key Patterns

### CQRS (Command Query Responsibility Segregation)

Separates read and write operations:

- **Commands**: Modify state (Create, Update, Delete)
- **Queries**: Read state (Get, List, Search)

Example:
```csharp
// Query
public record GetProductByIdQuery(int Id) : IRequest<ProductDto>;

// Handler
public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly IApplicationDbContext _context;
    
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .Where(p => p.Id == request.Id)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .FirstOrDefault();
    }
}
```

### MediatR Pipeline Behaviors

Pipeline behaviors wrap all requests:

1. **UnhandledExceptionBehaviour**: Catches and logs exceptions
2. **ValidationBehaviour**: Validates requests using FluentValidation
3. **PerformanceBehaviour**: Monitors and logs slow operations
4. **LoggingBehaviour**: Logs all requests

Behaviors execute in order for every request automatically.

### Domain Events

Entities raise events for significant business occurrences:

```csharp
public class Product : BaseAuditableEntity
{
    public static Product Create(...)
    {
        var product = new Product { ... };
        product.AddDomainEvent(new ProductCreatedEvent(product));
        return product;
    }
}
```

## Benefits of This Architecture

1. **Testability**: Each layer can be tested independently
2. **Maintainability**: Clear separation of concerns
3. **Flexibility**: Easy to swap implementations (e.g., change database)
4. **Scalability**: Well-organized code that scales with complexity
5. **Business Logic Protection**: Domain layer is pure and framework-agnostic

## Migration from Legacy Code

This application was migrated from a legacy ASP.NET MVC .NET Framework 4.8 application to modern Clean Architecture:

### Before (Legacy)
- Monolithic MVC application
- Business logic mixed with data access
- Static manager classes
- Direct Entity Framework usage throughout
- No clear separation of concerns

### After (Clean Architecture)
- Four distinct layers with clear responsibilities
- CQRS pattern for all operations
- Domain-driven design with rich entities
- Testable, maintainable, scalable architecture
- Modern .NET 10.0 with Minimal APIs

## Further Reading

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html)
- [Domain-Driven Design](https://martinfowler.com/tags/domain%20driven%20design.html)
