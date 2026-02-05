# Clean Architecture Implementation Guide

## Architecture Principles

This application implements Clean Architecture with strict dependency rules:

1. **Dependency Direction**: Dependencies point inward (Domain ← Application ← Infrastructure/Web)
2. **Domain Independence**: Domain layer has zero external dependencies
3. **Application Abstractions**: Application defines interfaces, Infrastructure implements them
4. **Testability**: All layers are independently testable with mocked dependencies

## Layer Responsibilities

### Domain Layer
**What it Contains:**
- Business entities with encapsulated business rules
- Value objects with equality based on value
- Domain events for significant business occurrences
- Domain exceptions for business rule violations
- No dependencies on infrastructure or frameworks

**Design Decisions:**
- Entities inherit from `BaseEntity` for common properties (Id, RowGuid, ModifiedDate)
- Domain events stored in entities and dispatched via interceptor
- Business logic methods on entities (e.g., `Product.UpdatePrice()`, `Product.Discontinue()`)
- Navigation properties without `virtual` keyword (no lazy loading)

### Application Layer
**What it Contains:**
- CQRS commands and queries using MediatR
- Request validators using FluentValidation
- DTOs for data transfer
- AutoMapper profiles for mappings
- Pipeline behaviors for cross-cutting concerns
- Application interfaces (contracts)

**Design Decisions:**
- Each use case = one command/query class
- Commands for writes (IRequest<TResponse>), Queries for reads (IRequest<TResult>)
- Validators run automatically via ValidationBehaviour
- No direct database access - uses IApplicationDbContext abstraction
- Handlers are thin - delegate to domain for business logic

**CQRS Pattern:**
```
Command/Query → Validator → Handler → Domain → DbContext → Database
                    ↓
            ValidationBehaviour
            LoggingBehaviour
            PerformanceBehaviour
```

### Infrastructure Layer
**What it Contains:**
- Entity Framework Core DbContext implementation
- Entity configurations using Fluent API (no attributes)
- Database interceptors for auditing and domain events
- Service implementations (IDateTime → DateTimeService)
- Database initialization and seeding

**Design Decisions:**
- Fluent API configurations instead of data annotations
- AuditableEntityInterceptor updates ModifiedDate automatically
- DispatchDomainEventsInterceptor publishes events before save
- DbContext implements IApplicationDbContext from Application layer
- Migrations stored in Infrastructure/Data/Migrations

### Web Layer (Presentation)
**What it Contains:**
- Minimal API endpoints organized by feature
- Endpoint group classes extending EndpointGroupBase
- Custom exception handler for ProblemDetails responses
- Swagger/OpenAPI configuration
- Dependency injection registration

**Design Decisions:**
- Endpoints dispatch commands/queries via ISender (MediatR)
- TypedResults for strongly-typed HTTP responses
- No business logic in endpoints (thin controllers)
- Exception handler maps application exceptions to HTTP status codes
- OpenAPI documentation generated automatically

## Dependency Injection Flow

```
Program.cs
  ├── AddApplicationServices()     (Application/DependencyInjection.cs)
  │   ├── MediatR with behaviors
  │   ├── AutoMapper with profiles
  │   └── FluentValidation validators
  │
  ├── AddInfrastructureServices()  (Infrastructure/DependencyInjection.cs)
  │   ├── DbContext with interceptors
  │   ├── IApplicationDbContext → DbContext
  │   ├── IDateTime → DateTimeService
  │   └── Database initializer
  │
  └── AddWebServices()             (Web/DependencyInjection.cs)
      ├── Exception handler
      └── OpenAPI/Swagger
```

## Request Pipeline

A typical request flows through:

1. **HTTP Request** → Minimal API endpoint
2. **Endpoint** → Dispatches command/query via ISender
3. **MediatR Pipeline**:
   - UnhandledExceptionBehaviour (catches errors)
   - LoggingBehaviour (logs request)
   - ValidationBehaviour (runs validators)
   - PerformanceBehaviour (monitors execution time)
4. **Handler** → Uses IApplicationDbContext
5. **DbContext** → Database interaction
6. **Interceptors** → Pre-save hooks (audit, events)
7. **Response** → Mapped to DTO and returned

## Entity Configuration Example

Domain entity (no EF attributes):
```csharp
public class Product : BaseEntity
{
    public string Name { get; set; }
    public decimal ListPrice { get; set; }
    
    public void UpdatePrice(decimal newPrice)
    {
        // Business rule validation
        if (newPrice <= 0)
            throw new InvalidProductException("Price must be positive");
            
        ListPrice = newPrice;
        AddDomainEvent(new ProductUpdatedEvent(Id));
    }
}
```

Infrastructure configuration (Fluent API):
```csharp
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product", "Production");
        builder.Property(p => p.Name).IsRequired().HasMaxLength(50);
        builder.Property(p => p.ListPrice).HasColumnType("decimal(19,4)");
        builder.Ignore(p => p.DomainEvents);
    }
}
```

## CQRS Example

**Query (Read):**
```csharp
// Query definition
public record GetProductByIdQuery(int ProductId) : IRequest<ProductDto>;

// Handler
public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken ct)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, ct);
            
        if (product == null)
            throw new NotFoundException(nameof(Product), request.ProductId);
            
        return _mapper.Map<ProductDto>(product);
    }
}
```

**Command (Write):**
```csharp
// Command definition
public record CreateProductCommand : IRequest<int>
{
    public string Name { get; init; }
    public decimal ListPrice { get; init; }
}

// Handler
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IApplicationDbContext _context;
    
    public async Task<int> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var product = new Product
        {
            Name = request.Name,
            ListPrice = request.ListPrice
        };
        
        product.MarkAsCreated(); // Raises domain event
        
        _context.Products.Add(product);
        await _context.SaveChangesAsync(ct);
        
        return product.Id;
    }
}

// Validator
public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ListPrice).GreaterThan(0);
    }
}
```

## Testing Strategy

### Domain Tests (Pure Unit Tests)
- Test business rules in entities
- Test value object equality
- Test domain event raising
- No mocking needed (pure domain logic)

### Application Tests (Unit Tests with Mocks)
- Mock IApplicationDbContext
- Mock IMapper
- Test handler logic
- Test validation rules
- Test exception scenarios

### Integration Tests (Database)
- Real DbContext against test database
- Test entity configurations
- Test interceptors
- Test complete data flows

### Functional Tests (End-to-End)
- Test HTTP endpoints
- Test complete request/response flows
- Test exception handling
- Test validation errors

## Best Practices

1. **Keep Domain Pure**: No framework dependencies in Domain layer
2. **Thin Handlers**: Handlers orchestrate, entities contain business logic
3. **Validate Early**: Validators run before handlers via pipeline
4. **Use Abstractions**: Application defines interfaces, Infrastructure implements
5. **Test Independently**: Each layer testable in isolation
6. **Explicit Over Implicit**: No magic strings, no lazy loading
7. **Events for Integration**: Domain events for cross-aggregate communication
8. **DTOs for Transfer**: Never expose entities directly in APIs

## Common Pitfalls to Avoid

❌ **Don't**: Put business logic in handlers
✅ **Do**: Put business logic in domain entities

❌ **Don't**: Reference Infrastructure from Application
✅ **Do**: Define interfaces in Application, implement in Infrastructure

❌ **Don't**: Use data annotations in domain entities
✅ **Do**: Use Fluent API configurations in Infrastructure

❌ **Don't**: Expose entities directly from endpoints
✅ **Do**: Map to DTOs for API responses

❌ **Don't**: Skip validation
✅ **Do**: Add FluentValidation validator for every command/query

## Extending the Application

### Adding a New Entity

1. **Domain**: Create entity in `Domain/Entities`
2. **Infrastructure**: Add configuration in `Data/Configurations`
3. **Application**: 
   - Add DTO in `Common/Models`
   - Add to AutoMapper profile
   - Add DbSet to IApplicationDbContext
4. **Migration**: Create migration for new table

### Adding a New Use Case

1. **Application**: 
   - Create command/query in `Features/{Entity}/{Commands|Queries}`
   - Create handler
   - Create validator
2. **Web**: Add endpoint to appropriate endpoint group
3. **Tests**: Add unit tests for handler

### Adding Cross-Cutting Concern

1. Create behavior in `Application/Common/Behaviours`
2. Register in `DependencyInjection.cs`
3. Behavior runs for all requests automatically

## Database Migrations

```bash
# Add migration
dotnet ef migrations add MigrationName --project AdventureWorks.Infrastructure --startup-project AdventureWorks.Web

# Update database
dotnet ef database update --project AdventureWorks.Infrastructure --startup-project AdventureWorks.Web

# Remove last migration
dotnet ef migrations remove --project AdventureWorks.Infrastructure --startup-project AdventureWorks.Web
```

## Monitoring and Observability

- **Logging**: All requests logged via LoggingBehaviour
- **Performance**: Slow requests (>500ms) logged via PerformanceBehaviour
- **Errors**: Unhandled exceptions caught and logged via UnhandledExceptionBehaviour
- **Health Checks**: `/health` endpoint for monitoring
- **Audit Trail**: ModifiedDate updated automatically via interceptor

## Dependency Verification

Verify correct dependencies using:
```bash
# Domain should have no external dependencies
dotnet list AdventureWorks.Domain package

# Application should only reference Domain
dotnet list AdventureWorks.Application package

# Infrastructure should reference Application
dotnet list AdventureWorks.Infrastructure package

# Web should reference Application and Infrastructure
dotnet list AdventureWorks.Web package
```

## Summary

This Clean Architecture implementation provides:
- ✅ Clear separation of concerns
- ✅ Dependency inversion throughout
- ✅ Testability at all layers
- ✅ CQRS for scalability
- ✅ Domain-driven design principles
- ✅ Cross-cutting concerns via behaviors
- ✅ Modern .NET practices (Minimal APIs, EF Core, MediatR)
