# CycleStore Architecture Documentation

## Table of Contents

1. [Overview](#overview)
2. [Clean Architecture Principles](#clean-architecture-principles)
3. [Layer Details](#layer-details)
4. [Design Patterns](#design-patterns)
5. [Data Flow](#data-flow)
6. [Dependencies](#dependencies)
7. [Technology Decisions](#technology-decisions)
8. [Security Architecture](#security-architecture)
9. [Performance Architecture](#performance-architecture)
10. [Scalability Considerations](#scalability-considerations)

## Overview

CycleStore follows **Clean Architecture** (also known as Onion Architecture or Hexagonal Architecture) as defined by Robert C. Martin. This architectural style emphasizes separation of concerns, testability, and independence from external frameworks and tools.

### Architectural Goals

1. **Independence of Frameworks**: The architecture doesn't depend on specific libraries or frameworks
2. **Testability**: Business logic can be tested without UI, database, or external dependencies
3. **Independence of UI**: The UI can change without changing business rules
4. **Independence of Database**: Business rules aren't bound to a specific database
5. **Independence of External Agencies**: Business rules don't know about external systems

## Clean Architecture Principles

### The Dependency Rule

**The most important rule**: Dependencies always point inward. Inner layers know nothing about outer layers.

```
┌──────────────────────────────────────────────────────┐
│         External (Frameworks & Drivers)              │
│  ┌────────────────────────────────────────────────┐  │
│  │    Interface Adapters (Controllers, Gateways)  │  │
│  │  ┌──────────────────────────────────────────┐  │  │
│  │  │   Application Business Rules (Use Cases)  │  │  │
│  │  │  ┌────────────────────────────────────┐  │  │  │
│  │  │  │  Enterprise Business Rules (Entities│  │  │  │
│  │  │  │  & Domain Logic)                    │  │  │  │
│  │  │  └────────────────────────────────────┘  │  │  │
│  │  └──────────────────────────────────────────┘  │  │
│  └────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────┘

Dependencies flow: Outer → Inner (never Inner → Outer)
```

### Layer Responsibilities

| Layer | Responsibility | Dependencies |
|-------|---------------|-------------|
| **Domain** | Business entities, rules, and interfaces | None |
| **Application** | Use cases and application-specific business rules | Domain only |
| **Infrastructure** | Implementation of external concerns | Domain, Application |
| **Presentation** | UI, API controllers, views | Application, Domain (via interfaces) |

## Layer Details

### 1. Domain Layer (`CycleStore.Domain`)

**Purpose**: Contains enterprise business logic and entities.

**Key Components**:
- **Entities**: Core business objects with identity
  - `Product`: Represents a product in the catalog
  - `ProductCategory`: Product categories
  - `ProductSubcategory`: Product subcategories

- **Value Objects**: Objects without conceptual identity
  - `Price`: Monetary values with currency
  - `ProductDimensions`: Product size measurements
  - `ProductIdentifier`: Product SKU and model number

- **Domain Events**: Significant occurrences in the domain
  - `ProductCreatedEvent`
  - `PriceChangedEvent`

- **Interfaces**: Contracts for external concerns
  - `IProductRepository`
  - `ICategoryRepository`

- **Exceptions**: Domain-specific errors
  - `DomainException`
  - `InvalidPriceException`

**Characteristics**:
- ✅ NO dependencies on other layers
- ✅ NO dependencies on frameworks
- ✅ Contains only business logic
- ✅ Highly testable

**Example Entity**:
```csharp
public class Product : BaseEntity
{
    private readonly List<ProductReview> _reviews = new();

    public ProductIdentifier Identifier { get; private set; }
    public string Name { get; private set; }
    public Price ListPrice { get; private set; }
    public ProductDimensions? Dimensions { get; private set; }

    // Business logic
    public void UpdatePrice(Price newPrice)
    {
        if (newPrice.Amount < 0)
            throw new InvalidPriceException("Price cannot be negative");

        ListPrice = newPrice;
        AddDomainEvent(new PriceChangedEvent(this, newPrice));
    }
}
```

### 2. Application Layer (`CycleStore.Application`)

**Purpose**: Implements use cases and application-specific business rules.

**Key Components**:
- **Commands** (CQRS Write Operations)
  - `CreateProductCommand`
  - `UpdateProductPriceCommand`

- **Queries** (CQRS Read Operations)
  - `GetProductByIdQuery`
  - `GetProductsWithPaginationQuery`

- **Command/Query Handlers**
  - `CreateProductCommandHandler`
  - `GetProductByIdQueryHandler`

- **DTOs** (Data Transfer Objects)
  - `ProductDto`
  - `CategoryDto`

- **Validators** (FluentValidation)
  - `CreateProductCommandValidator`

- **Mappings** (AutoMapper)
  - `ProductMappingProfile`

**Characteristics**:
- ✅ Depends ONLY on Domain layer
- ✅ Contains use case orchestration
- ✅ No framework dependencies
- ✅ Testable with mocked repositories

**Example Use Case**:
```csharp
public class GetProductByIdQueryHandler
    : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public async Task<ProductDto> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id);

        if (product == null)
            throw new NotFoundException($"Product {request.Id} not found");

        return _mapper.Map<ProductDto>(product);
    }
}
```

### 3. Infrastructure Layer (`CycleStore.Infrastructure`)

**Purpose**: Implements external concerns and technical capabilities.

**Key Components**:
- **Data Access**
  - `CycleStoreDbContext`: EF Core DbContext
  - `ProductRepository`: Repository implementation
  - Entity Configurations (Fluent API)

- **Caching**
  - `MemoryCacheService`
  - `DistributedCacheService`

- **Logging**
  - Serilog configuration
  - Log enrichers

- **External Services**
  - Email service
  - File storage service

- **Monitoring**
  - Metrics collection
  - Health checks

**Characteristics**:
- ✅ Implements interfaces from Domain/Application
- ✅ Contains framework-specific code
- ✅ Database access logic
- ✅ Third-party integrations

**Example Repository**:
```csharp
public class ProductRepository : IProductRepository
{
    private readonly CycleStoreDbContext _context;
    private readonly ILogger<ProductRepository> _logger;

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Subcategory)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task<PagedResult<Product>> GetPagedAsync(
        int pageNumber, int pageSize)
    {
        var query = _context.Products
            .Where(p => !p.IsDiscontinued)
            .OrderBy(p => p.Name);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Product>(items, totalCount, pageNumber, pageSize);
    }
}
```

### 4. Presentation Layer (`CycleStore.Web`)

**Purpose**: Handles user interface and API endpoints.

**Key Components**:
- **API Controllers**
  - `ProductsController`: Product endpoints
  - `CategoriesController`: Category endpoints

- **Views** (Razor)
  - Product listing pages
  - Product detail pages

- **Middleware**
  - Exception handling middleware
  - Request logging middleware
  - Rate limiting middleware

- **Configuration**
  - Dependency injection setup
  - API versioning configuration
  - Swagger configuration

- **Models/ViewModels**
  - Presentation-specific models

**Characteristics**:
- ✅ Depends on Application layer
- ✅ Contains HTTP-specific logic
- ✅ Transforms DTOs to API responses
- ✅ Handles authentication/authorization

**Example Controller**:
```csharp
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<ProductDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetProduct(int id)
    {
        var query = new GetProductByIdQuery { ProductId = id };
        var product = await _mediator.Send(query);

        return Ok(ApiResponse<ProductDto>.SuccessResponse(
            product,
            "Product retrieved successfully"));
    }
}
```

## Design Patterns

### 1. CQRS (Command Query Responsibility Segregation)

**Purpose**: Separate read and write operations for better performance and scalability.

**Implementation**:
- **Commands**: Modify state (Create, Update, Delete)
- **Queries**: Read state (Get, List, Search)

**Benefits**:
- Optimized read and write models
- Independent scaling of reads and writes
- Clear separation of concerns

### 2. Repository Pattern

**Purpose**: Abstract data access logic.

**Implementation**:
```csharp
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<PagedResult<Product>> GetPagedAsync(int pageNumber, int pageSize);
    Task<Product> AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}
```

**Benefits**:
- Testable without database
- Centralized data access logic
- Easy to swap implementations

### 3. Mediator Pattern (MediatR)

**Purpose**: Decouple request/response handling.

**Implementation**:
- Controllers send commands/queries to MediatR
- MediatR routes to appropriate handler
- Handler executes business logic

**Benefits**:
- Loose coupling
- Single Responsibility Principle
- Easy to add cross-cutting concerns (logging, validation)

### 4. Dependency Injection

**Purpose**: Invert dependencies and enable testability.

**Implementation**:
- All dependencies registered in `Program.cs`
- Constructor injection throughout
- Interface-based dependencies

### 5. Unit of Work Pattern

**Purpose**: Manage transactions across multiple repositories.

**Implementation**:
- DbContext acts as Unit of Work
- SaveChanges commits transaction

### 6. Specification Pattern

**Purpose**: Encapsulate query logic.

**Implementation**:
```csharp
public class ActiveProductsSpecification : Specification<Product>
{
    public override Expression<Func<Product, bool>> ToExpression()
    {
        return p => !p.IsDiscontinued && p.IsAvailable;
    }
}
```

## Data Flow

### Request Flow (Read Operation)

```
1. HTTP Request
   ↓
2. Controller receives request
   ↓
3. Controller creates Query object
   ↓
4. MediatR sends Query to Handler
   ↓
5. Handler uses Repository (via interface)
   ↓
6. Repository queries Database
   ↓
7. Entity returned to Handler
   ↓
8. Handler maps Entity to DTO
   ↓
9. DTO returned to Controller
   ↓
10. Controller wraps in ApiResponse
   ↓
11. HTTP Response (JSON)
```

### Command Flow (Write Operation)

```
1. HTTP Request (POST/PUT/DELETE)
   ↓
2. Controller receives request
   ↓
3. Controller creates Command object
   ↓
4. MediatR sends Command to Handler
   ↓
5. Handler validates Command (FluentValidation)
   ↓
6. Handler uses Repository to get/create Entity
   ↓
7. Handler applies business logic to Entity
   ↓
8. Handler saves Entity via Repository
   ↓
9. Handler returns result
   ↓
10. Controller returns HTTP Response
```

## Dependencies

### Dependency Graph

```
CycleStore.Web
    ↓ (depends on)
CycleStore.Application
    ↓ (depends on)
CycleStore.Domain
    ↑ (implemented by)
CycleStore.Infrastructure
```

### NuGet Package Dependencies

**Domain Layer**:
- None (pure C# logic)

**Application Layer**:
- MediatR
- FluentValidation
- AutoMapper

**Infrastructure Layer**:
- Entity Framework Core
- SQL Server Provider
- Serilog
- Azure Storage (optional)

**Presentation Layer**:
- ASP.NET Core
- Swashbuckle (Swagger)
- FluentValidation.AspNetCore

## Technology Decisions

### Why Clean Architecture?

**Pros**:
- ✅ Highly testable
- ✅ Framework-independent core
- ✅ Easy to maintain and extend
- ✅ Business logic protected from external changes

**Cons**:
- ❌ More initial complexity
- ❌ More files/classes
- ❌ Learning curve for team

**Decision**: Benefits outweigh costs for long-term maintainability

### Why CQRS?

**Rationale**:
- Different read and write requirements
- Read operations far outnumber writes
- Enables read-side optimization (caching, denormalization)

### Why Entity Framework Core?

**Pros**:
- ✅ Mature and well-supported
- ✅ Migrations for schema versioning
- ✅ LINQ for type-safe queries
- ✅ Change tracking

**Alternatives Considered**:
- Dapper (decided against due to lack of migrations)
- Raw ADO.NET (decided against due to verbosity)

### Why MediatR?

**Rationale**:
- Implements Mediator pattern cleanly
- Enables pipeline behaviors (logging, validation)
- Reduces controller complexity

## Security Architecture

### Authentication

- **JWT Tokens**: For API authentication
- **API Keys**: For service-to-service authentication
- **Cookie Authentication**: For web UI

### Authorization

- **Role-Based Access Control (RBAC)**
- **Policy-Based Authorization**
- **Resource-Based Authorization**

### Data Protection

- **Encryption at Rest**: Sensitive data encrypted in database
- **Encryption in Transit**: HTTPS/TLS for all communications
- **Secret Management**: Azure Key Vault / Environment Variables

### Security Headers

- HSTS (HTTP Strict Transport Security)
- Content Security Policy (CSP)
- X-Frame-Options
- X-Content-Type-Options

## Performance Architecture

### Caching Strategy

**Layers**:
1. **Response Caching**: HTTP response caching
2. **Memory Cache**: In-memory caching for frequently accessed data
3. **Distributed Cache**: Redis for shared caching across instances

**What to Cache**:
- Product catalogs
- Category hierarchies
- Configuration data
- User sessions

### Database Optimization

- **Indexes**: Strategic indexes on frequently queried columns
- **Query Optimization**: Use of `.AsNoTracking()` for read-only queries
- **Connection Pooling**: Efficient connection management
- **Compiled Queries**: Pre-compiled LINQ queries for hot paths

### Async/Await

All I/O operations are asynchronous to maximize thread utilization.

## Scalability Considerations

### Horizontal Scaling

- **Stateless Design**: No session state on web servers
- **Load Balancing**: Multiple web server instances
- **Database Scaling**: Read replicas for read-heavy workloads

### Vertical Scaling

- **Resource Optimization**: Efficient memory and CPU usage
- **Connection Pooling**: Limited database connections

### Future Considerations

- **Microservices**: Potential split into Product Service, Order Service, etc.
- **Event-Driven Architecture**: Async communication via message queue
- **CQRS with Event Sourcing**: Store all state changes as events

## Conclusion

The CycleStore architecture provides a solid foundation for a maintainable, testable, and scalable e-commerce application. By following Clean Architecture principles and applying proven design patterns, the system is well-positioned for future growth and changes.

## Additional Resources

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Domain-Driven Design by Eric Evans](https://domainlanguage.com/ddd/)
- [Microsoft Architecture Guidelines](https://docs.microsoft.com/en-us/dotnet/architecture/)

---

**Document Version**: 1.0
**Last Updated**: February 2026
**Maintained By**: CycleStore Architecture Team
