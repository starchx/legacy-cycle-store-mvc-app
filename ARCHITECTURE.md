# Clean Architecture - Detailed Architecture Guide

## Overview

This application implements Clean Architecture (also known as Onion Architecture or Hexagonal Architecture) to achieve:
- **Testability**: Easy to test each layer independently
- **Maintainability**: Changes isolated to specific layers
- **Flexibility**: Business logic independent of frameworks and databases
- **Separation of Concerns**: Each layer has a clear responsibility

## Layer Dependencies

```
┌─────────────────────────────────────────┐
│           Web Layer                      │
│    (Minimal APIs, Controllers)           │
└───────────────┬─────────────────────────┘
                │
┌───────────────▼─────────────────────────┐
│      Infrastructure Layer                │
│  (EF Core, DbContext, External Services) │
└───────────────┬─────────────────────────┘
                │
┌───────────────▼─────────────────────────┐
│       Application Layer                  │
│  (CQRS, Behaviors, Interfaces, DTOs)     │
└───────────────┬─────────────────────────┘
                │
┌───────────────▼─────────────────────────┐
│         Domain Layer                     │
│   (Entities, Value Objects, Events)      │
│         (No Dependencies)                │
└─────────────────────────────────────────┘
```

## Domain Layer

### Responsibility
Contains enterprise business rules and entities. This is the heart of the application.

### Contains
- **Entities**: Core business objects (`Product`, `ProductCategory`, `ProductSubcategory`)
- **Value Objects**: Immutable objects defined by their values
- **Domain Events**: Notifications of significant business occurrences
- **Domain Exceptions**: Business rule violations
- **Enums and Constants**: Domain-specific enumerations

### Key Characteristics
- **Zero external dependencies**
- No references to frameworks, databases, or UI
- Pure C# classes with business logic
- Private setters for encapsulation
- Validation in constructors and methods

### Example: Product Entity

```csharp
public class Product : BaseAuditableEntity
{
    public string Name { get; private set; }
    public decimal ListPrice { get; private set; }
    
    public Product(string name, decimal listPrice)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name required");
        if (listPrice < 0)
            throw new ArgumentException("Price cannot be negative");
            
        Name = name;
        ListPrice = listPrice;
    }
    
    public void UpdatePricing(decimal listPrice)
    {
        if (listPrice < 0)
            throw new ArgumentException("Price cannot be negative");
        ListPrice = listPrice;
    }
}
```

## Application Layer

### Responsibility
Contains application-specific business rules, use cases, and orchestration logic.

### Contains
- **CQRS Commands and Queries**: Use case implementations
- **Handlers**: Execute commands and queries
- **Validators**: Input validation using FluentValidation
- **DTOs**: Data transfer objects for external communication
- **Interfaces**: Abstractions for infrastructure concerns
- **Pipeline Behaviors**: Cross-cutting concerns (validation, logging, performance)
- **Mapping Profiles**: AutoMapper configurations

### CQRS Pattern

#### Queries (Read Operations)
```csharp
// Query - defines what data we want
public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;

// Validator - validates input
public class GetProductByIdQueryValidator : AbstractValidator<GetProductByIdQuery>
{
    public GetProductByIdQueryValidator()
    {
        RuleFor(v => v.Id).GreaterThan(0);
    }
}

// Handler - executes the query
public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    
    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken ct)
    {
        return await _context.Products
            .Where(p => p.Id == request.Id)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
    }
}
```

### Pipeline Behaviors

Pipeline behaviors are executed for ALL requests automatically:

1. **UnhandledExceptionBehaviour** - Catches and logs exceptions
2. **ValidationBehaviour** - Validates input using FluentValidation
3. **PerformanceBehaviour** - Monitors execution time (warns if > 500ms)
4. **LoggingBehaviour** - Logs request details

```csharp
// Execution order for every request:
Request → UnhandledException → Validation → Performance → Logging → Handler → Response
```

### IApplicationDbContext Interface

Abstraction over Entity Framework DbContext:

```csharp
public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    DbSet<ProductCategory> ProductCategories { get; }
    DbSet<ProductSubcategory> ProductSubcategories { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
```

## Infrastructure Layer

### Responsibility
Implements interfaces defined in Application layer. Handles data persistence, external services, and infrastructure concerns.

### Contains
- **ApplicationDbContext**: EF Core DbContext implementation
- **Entity Configurations**: Fluent API mappings
- **Interceptors**: Audit fields, domain events
- **Repository Implementations** (if needed)
- **External Service Integrations**

### Entity Configuration

Uses Fluent API instead of attributes to keep Domain clean:

```csharp
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product", "Production");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("ProductID");
        builder.Property(e => e.Name).IsRequired().HasMaxLength(50);
        builder.Property(e => e.ListPrice).HasColumnType("decimal(19, 4)");
        
        // Ignore audit fields if they don't exist in database
        builder.Ignore(e => e.Created);
        builder.Ignore(e => e.CreatedBy);
    }
}
```

### Interceptors

**AuditableEntityInterceptor**: Automatically sets audit fields
```csharp
// Before SaveChanges:
// - Sets Created/CreatedBy for new entities
// - Sets LastModified/LastModifiedBy for modified entities
```

**DispatchDomainEventsInterceptor**: Publishes domain events
```csharp
// Before SaveChanges:
// - Collects domain events from entities
// - Publishes them via MediatR
// - Clears events from entities
```

## Web Layer

### Responsibility
Handles HTTP requests, routes to appropriate handlers, returns responses.

### Minimal API Endpoints

Organized into endpoint groups for clean API structure:

```csharp
public class Products : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");
        
        group.MapGet("/{id:int}", async (int id, ISender sender) =>
        {
            var result = await sender.Send(new GetProductByIdQuery(id));
            return result is not null ? Results.Ok(result) : Results.NotFound();
        })
        .WithName("GetProductById")
        .WithOpenApi();
    }
}
```

### Exception Handling

Global exception handler converts exceptions to ProblemDetails (RFC 7807):

- `ValidationException` → 400 Bad Request with error details
- `NotFoundException` → 404 Not Found
- `ForbiddenAccessException` → 403 Forbidden
- Other exceptions → 500 Internal Server Error

### Dependency Injection

Each layer registers its services through extension methods:

```csharp
// Program.cs
builder.Services.AddApplicationServices();     // MediatR, validators, behaviors
builder.Services.AddInfrastructureServices();  // DbContext, interceptors
builder.Services.AddWebServices();             // Exception handler, Swagger
```

## Design Patterns

### CQRS (Command Query Responsibility Segregation)
- **Commands**: Change state (Create, Update, Delete)
- **Queries**: Read data (no side effects)
- Separate models optimize for different concerns

### Repository Pattern (via IApplicationDbContext)
- Abstract data access through interface
- Makes testing easier (mock the interface)
- Allows switching database implementations

### Mediator Pattern (via MediatR)
- Decouples request senders from handlers
- Enables pipeline behaviors for cross-cutting concerns
- Simplifies controller/endpoint code

### Interceptor Pattern
- Intercepts SaveChanges to add audit trails
- Dispatches domain events before persisting
- Keeps domain entities clean

## Testing Strategy

### Domain Unit Tests
- Test entity validation rules
- Test business logic methods
- No external dependencies (pure C#)

### Application Unit Tests
- Test query/command handlers with mocked DbContext
- Test validators ensure rules fire correctly
- Test DTOs and mappings

### Infrastructure Integration Tests
- Test with InMemory database
- Verify entity configurations
- Test interceptors execute correctly

## Adding New Features

### Adding a New Query

1. **Create Query Record**
```csharp
// Application/Features/Products/Queries/GetProductsByColor/
public record GetProductsByColorQuery(string Color) : IRequest<List<ProductDto>>;
```

2. **Create Validator** (optional)
```csharp
public class GetProductsByColorQueryValidator : AbstractValidator<GetProductsByColorQuery>
{
    public GetProductsByColorQueryValidator()
    {
        RuleFor(v => v.Color).NotEmpty();
    }
}
```

3. **Create Handler**
```csharp
public class Handler : IRequestHandler<GetProductsByColorQuery, List<ProductDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    
    public async Task<List<ProductDto>> Handle(GetProductsByColorQuery request, CancellationToken ct)
    {
        return await _context.Products
            .Where(p => p.Color == request.Color)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);
    }
}
```

4. **Create Endpoint**
```csharp
// Add to Products.cs endpoint group
group.MapGet("/by-color/{color}", async (string color, ISender sender) =>
{
    var result = await sender.Send(new GetProductsByColorQuery(color));
    return Results.Ok(result);
});
```

**That's it!** Pipeline behaviors (validation, logging, etc.) execute automatically.

## Benefits Achieved

### Testability
- Each layer tested independently
- Mocked dependencies in unit tests
- No database required for most tests

### Maintainability
- Clear separation of concerns
- Changes isolated to specific layers
- Easy to understand and modify

### Flexibility
- Swap databases without changing business logic
- Add new features without affecting existing code
- Replace UI without touching domain

### Quality
- Automatic validation for all requests
- Logging and performance monitoring built-in
- Consistent error handling

## Cross-Cutting Concerns

All handled automatically by pipeline behaviors:

- **Validation**: FluentValidation rules enforced before execution
- **Logging**: All requests logged with details
- **Performance**: Slow operations automatically detected
- **Exception Handling**: Consistent error responses
- **Audit Trail**: Who did what when (via interceptors)

## Best Practices

1. **Keep Domain Pure**: No framework dependencies in Domain layer
2. **Use Interfaces**: Abstract infrastructure concerns in Application layer
3. **Validate Early**: Use FluentValidation in Application layer
4. **Project Queries**: Use AutoMapper ProjectTo for efficient database queries
5. **Use Records**: For immutable queries and commands
6. **Strong Typing**: Use TypedResults for compile-time safety
7. **Async All the Way**: Use async/await throughout the stack

## Further Reading

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html)
- [MediatR Documentation](https://github.com/jbogard/MediatR)
- [FluentValidation Documentation](https://docs.fluentvalidation.net/)
