# ADR 002: CQRS Pattern with MediatR

**Date**: 2024-01-20
**Status**: Accepted
**Deciders**: Architecture Team, Development Lead
**Related**: ADR 001 (Clean Architecture)

## Context

In Clean Architecture, the Application layer contains use cases that orchestrate business logic. We needed to decide how to structure and implement these use cases in a consistent, maintainable way.

### Requirements

- Clear separation between read and write operations
- Consistent pattern for all use cases
- Easy to add cross-cutting concerns (logging, validation)
- Support for complex queries without polluting domain model
- Performance optimization for read-heavy operations

## Decision

We will implement the **CQRS (Command Query Responsibility Segregation)** pattern using the **MediatR** library in the Application layer.

### Pattern Structure

**Commands** (Write Operations):
```csharp
public class CreateProductCommand : IRequest<ProductDto>
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    // ... other properties
}

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Validation, business logic, persistence
    }
}
```

**Queries** (Read Operations):
```csharp
public class GetProductByIdQuery : IRequest<ProductDto>
{
    public int ProductId { get; set; }
}

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        // Read from repository, map to DTO
    }
}
```

### MediatR Pipeline

```
Request → MediatR → [Validation] → [Logging] → Handler → Response
```

## Consequences

### Positive

- ✅ **Clear Separation**: Distinct read and write models
- ✅ **Single Responsibility**: Each handler does one thing
- ✅ **Testability**: Easy to test handlers in isolation
- ✅ **Extensibility**: Pipeline behaviors for cross-cutting concerns
- ✅ **Performance**: Can optimize queries independently of commands
- ✅ **Maintainability**: Consistent pattern across application
- ✅ **Decoupling**: Controllers don't directly depend on repositories

### Negative

- ❌ **More Files**: Each operation requires query/command + handler
- ❌ **Learning Curve**: Team needs to understand CQRS and MediatR
- ❌ **Potential Overkill**: Simple CRUD may seem over-engineered
- ❌ **Mapping Overhead**: DTOs require mapping from/to entities

## Alternatives Considered

### 1. Traditional Service Layer

**Example**:
```csharp
public class ProductService
{
    public Task<Product> GetById(int id) { }
    public Task<Product> Create(Product product) { }
    public Task Update(Product product) { }
    public Task Delete(int id) { }
}
```

**Pros**:
- Simple and familiar pattern
- Less code overhead
- Fewer files to manage

**Cons**:
- Services can become bloated
- No separation of read/write concerns
- Harder to add cross-cutting concerns
- Violates SRP at scale

**Decision**: Rejected due to scalability concerns

### 2. Direct Repository Access from Controllers

**Pros**:
- Minimal layers
- Fastest development initially

**Cons**:
- Violates Clean Architecture principles
- Business logic leaks into controllers
- Very hard to test
- Tight coupling

**Decision**: Rejected; violates architectural goals

### 3. Full Event Sourcing CQRS

**Pros**:
- Complete audit trail
- Time-travel debugging
- Highly scalable

**Cons**:
- Significant complexity
- Eventual consistency challenges
- Requires event store infrastructure
- Steep learning curve

**Decision**: Deferred; current CQRS provides migration path

## Implementation Guidelines

### Command Naming Convention

- `Create{Entity}Command`
- `Update{Entity}Command`
- `Delete{Entity}Command`
- `{Action}{Entity}Command`

### Query Naming Convention

- `Get{Entity}ByIdQuery`
- `Get{Entity}ListQuery`
- `Get{Entity}sWith{Criteria}Query`

### Handler Responsibilities

**Command Handlers**:
1. Validate input (or use FluentValidation pipeline)
2. Load necessary entities from repository
3. Execute business logic
4. Persist changes
5. Return result DTO

**Query Handlers**:
1. Execute optimized database query
2. Map result to DTO
3. Return DTO

### Pipeline Behaviors

```csharp
// Validation Behavior
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next)
    {
        // Validate request
        // Call next if valid, throw if invalid
    }
}

// Logging Behavior
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next)
    {
        // Log request
        // Call next
        // Log response/error
    }
}
```

### Registration

```csharp
services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
});

services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
```

## Performance Considerations

### Read Optimization

- Use `.AsNoTracking()` for read-only queries
- Implement caching in query handlers
- Use projections instead of full entities
- Consider read replicas for scaling

### Write Optimization

- Keep command handlers focused
- Use bulk operations where appropriate
- Implement optimistic concurrency
- Consider async processing for non-critical writes

## Testing Strategy

### Unit Testing Handlers

```csharp
[Fact]
public async Task Handle_ValidProduct_ReturnsDto()
{
    // Arrange
    var mockRepo = new Mock<IProductRepository>();
    var handler = new GetProductByIdQueryHandler(mockRepo.Object, mapper);
    var query = new GetProductByIdQuery { ProductId = 1 };

    // Act
    var result = await handler.Handle(query, CancellationToken.None);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(1, result.ProductId);
}
```

## Migration Strategy

### Phase 1: New Features (Completed)
All new features implemented using CQRS pattern

### Phase 2: Refactor Existing (In Progress)
Gradually refactor existing controllers to use MediatR

### Phase 3: Remove Old Services (Planned)
Remove traditional service layer once migration complete

## Monitoring

### Metrics to Track

- Command/Query execution time
- Success/failure rates
- Validation failure rates
- Most frequently used operations

### Logging

Each handler logs:
- Request received
- Execution time
- Success/failure
- Exception details (if any)

## References

- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html) by Martin Fowler
- [MediatR Library](https://github.com/jbogard/MediatR)
- [CQRS Journey](https://docs.microsoft.com/en-us/previous-versions/msp-n-p/jj554200(v=pandp.10)) by Microsoft

## Review

**Next Review Date**: 2024-07-20 (6 months)
**Review Criteria**: Assess developer satisfaction, performance impact, and whether full CQRS with event sourcing is needed
