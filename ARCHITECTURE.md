# AdventureWorks Architecture Documentation

## Overview

This document describes the architecture of the AdventureWorks Clean Architecture implementation.

## Clean Architecture Layers

### Layer Dependencies

```
┌─────────────────────────────────────┐
│          Web Layer                  │  ← Presentation (Minimal APIs)
│    (Endpoints, Middleware)          │
└─────────────────────────────────────┘
              ↓ depends on
┌─────────────────────────────────────┐
│     Infrastructure Layer            │  ← Data Access & External Services
│  (DbContext, Configurations)        │
└─────────────────────────────────────┘
              ↓ depends on
┌─────────────────────────────────────┐
│     Application Layer               │  ← Use Cases (CQRS)
│  (Queries, Handlers, Behaviours)    │
└─────────────────────────────────────┘
              ↓ depends on
┌─────────────────────────────────────┐
│      Domain Layer                   │  ← Business Logic (Entities, Rules)
│  (Entities, Value Objects, Events)  │
└─────────────────────────────────────┘
```

## Domain Model

### Entities

**Product**
- Core entity representing products in the catalog
- Properties: Name, ProductNumber, Color, ListPrice, StandardCost, Size, Weight, etc.
- Business Methods:
  - `IsDiscontinued()` - Checks if product is discontinued
  - `IsAvailableForSale()` - Checks if product is currently available
  - `UpdatePrice(listPrice, standardCost)` - Updates product pricing
  - `Discontinue()` - Marks product as discontinued

**ProductCategory**
- Represents product categories (Bikes, Components, Clothing, Accessories)
- Contains collection of subcategories
- Methods for managing subcategory relationships

**ProductSubcategory**
- Links products to categories
- Contains validation logic for subcategory names

### Value Objects

**Money**
- Represents monetary values with currency
- Provides arithmetic operations (+, -, *)
- Ensures non-negative amounts

**Color**
- Represents product colors
- Implements value object equality
- Provides string conversion operators

### Domain Events

**ProductCreated**
- Raised when a new product is created
- Properties: ProductId, ProductName, CreatedAt

**ProductPriceChanged**
- Raised when product price is updated
- Properties: ProductId, OldListPrice, NewListPrice, OldStandardCost, NewStandardCost, ChangedAt

## Application Layer (CQRS)

### Query Pattern

All read operations follow the CQRS query pattern:

```
Query (Request) → Validator → Handler → DTO (Response)
```

Example: GetProductByName
1. Query: `GetProductByNameQuery(name)`
2. Validator: Ensures name is not empty and <= 50 chars
3. Handler: Queries database, maps to DTO
4. Response: `ProductDto` or null

### Implemented Queries

**Product Queries**
- `GetProductByNameQuery` - Find product by exact name match
- `GetProductsByCategoryQuery` - Find products by subcategory name
- `GetProductByIdQuery` - Find product by ID

**Category Queries**
- `GetMainCategoriesQuery` - Get all product categories
- `GetCategoryByNameQuery` - Find category by name

### Pipeline Behaviors

All requests flow through behaviors in this order:

1. **UnhandledExceptionBehaviour** (Outermost)
   - Catches all unhandled exceptions
   - Logs exception details
   - Re-throws for global exception handler

2. **PerformanceBehaviour**
   - Measures request execution time
   - Logs warning if > 500ms
   - Helps identify performance bottlenecks

3. **LoggingBehaviour**
   - Logs request and response
   - Provides audit trail
   - Useful for debugging

4. **ValidationBehaviour** (Innermost, before handler)
   - Runs FluentValidation validators
   - Collects all validation errors
   - Throws ValidationException if invalid

5. **Handler** (Core business logic)
   - Executes the actual use case
   - Returns result

### DTOs (Data Transfer Objects)

**ProductDto**
- Flattened representation of Product entity
- Includes computed properties (IsDiscontinued, IsAvailableForSale)
- Optimized for API responses

**ProductCategoryDto**
- Simple category representation
- Id and Name only

**ProductSubcategoryDto**
- Subcategory with category reference
- Id, Name, ProductCategoryID

## Infrastructure Layer

### Database Context

**ApplicationDbContext**
- Implements IApplicationDbContext interface
- Extends DbContext
- Applies entity configurations from assembly
- Uses interceptors for cross-cutting concerns

### Entity Configurations (Fluent API)

**ProductConfiguration**
- Maps Product entity to SalesLT.Product table
- Configures properties (Name: required, max 50; Color: max 15; etc.)
- Sets up indexes (Name, ProductNumber unique, RowGuid unique)
- Maps column types (money, decimal)

**ProductCategoryConfiguration**
- Maps to SalesLT.ProductCategory table
- Configures properties and indexes

**ProductSubcategoryConfiguration**
- Maps to SalesLT.ProductSubcategory table
- Sets up foreign key to ProductCategory

### Interceptors

**AuditableEntityInterceptor**
- Automatically sets ModifiedDate on entity changes
- Generates RowGuid for new entities
- Runs on SaveChanges/SaveChangesAsync

**DispatchDomainEventsInterceptor**
- Collects domain events from entities
- Dispatches events before SaveChanges
- Clears events after dispatch

### Database Initialization

**ApplicationDbContextInitialiser**
- `MigrateAsync()` - Applies EF Core migrations
- `SeedAsync()` - Seeds default data (idempotent)
- Seeds 4 product categories: Bikes, Components, Clothing, Accessories

## Web Layer (Minimal APIs)

### Endpoint Groups

**EndpointGroupBase**
- Abstract base class for endpoint groups
- Provides Map method for route configuration

**ProductsEndpoints**
- GET /api/products/{name}
- GET /api/products/category/{categoryName}
- GET /api/products/id/{id}
- Uses TypedResults for strongly-typed responses

**ProductCategoriesEndpoints**
- GET /api/categories
- GET /api/categories/{name}

### Exception Handling

**CustomExceptionHandler**
- Implements IExceptionHandler
- Maps exceptions to ProblemDetails (RFC 7807):
  - NotFoundException → 404
  - ValidationException → 400 (with error details)
  - Other exceptions → 500

### Middleware Pipeline

1. Exception Handler (global error handling)
2. Swagger UI (development only)
3. HTTPS Redirection
4. Health Checks (/health)
5. Endpoints (API routes)

## Data Flow Example

### GET /api/products/{name}

```
1. HTTP Request → ProductsEndpoints.GetProductByName(name)
2. Creates GetProductByNameQuery(name)
3. Dispatches through ISender (MediatR)
4. UnhandledExceptionBehaviour (wraps execution)
5. PerformanceBehaviour (measures time)
6. LoggingBehaviour (logs request)
7. ValidationBehaviour (validates name)
8. GetProductByNameQueryHandler
   - Queries IApplicationDbContext
   - Projects to ProductDto using AutoMapper
   - Returns ProductDto or null
9. LoggingBehaviour (logs response)
10. PerformanceBehaviour (checks if > 500ms)
11. ProductsEndpoints returns TypedResults.Ok or NotFound
12. CustomExceptionHandler (if exception occurred)
13. HTTP Response
```

## Design Patterns Used

1. **Clean Architecture** - Layered architecture with dependency rule
2. **CQRS** - Separation of reads (queries) and writes (commands)
3. **Mediator** - MediatR for decoupled request/response handling
4. **Repository Pattern** - IApplicationDbContext abstracts data access
5. **Pipeline Pattern** - Behaviors for cross-cutting concerns
6. **Value Object** - Money, Color with value-based equality
7. **Domain Events** - Capture and react to domain state changes
8. **DTO Pattern** - Separate domain entities from API responses
9. **Dependency Injection** - Constructor injection throughout
10. **Builder Pattern** - WebApplicationBuilder for configuration

## Testing Strategy

### Domain Unit Tests
- Test entity business rules
- Test value object equality
- Test domain event raising
- No external dependencies

### Application Unit Tests
- Test handlers with mocked IApplicationDbContext
- Test validation logic
- Test DTO mappings
- Isolated from database

### Application Functional Tests
- Test complete use case flows
- Test pipeline behaviors
- Test exception handling
- Test validation errors

### Infrastructure Integration Tests
- Test actual database operations
- Test entity configurations
- Test interceptors
- Uses InMemory database

### Web Functional Tests
- Test HTTP endpoints end-to-end
- Test exception handling middleware
- Test response formats
- Uses WebApplicationFactory

## Security Considerations

1. **Connection String** - Stored in appsettings.json, should use secrets management in production
2. **HTTPS** - Enforced via UseHttpsRedirection middleware
3. **Input Validation** - FluentValidation validates all inputs
4. **SQL Injection** - Prevented by EF Core parameterized queries
5. **Exception Details** - ProblemDetails format prevents information leakage

## Performance Considerations

1. **Projection Queries** - AutoMapper ProjectTo avoids loading full entities
2. **Async/Await** - All database operations are async
3. **Performance Monitoring** - PerformanceBehaviour logs slow requests (> 500ms)
4. **Connection Pooling** - EF Core manages connection pool
5. **Interceptors** - Lightweight, run only on SaveChanges

## Future Enhancements

1. **Commands** - Add Create/Update/Delete operations
2. **Authentication** - Add JWT authentication
3. **Authorization** - Add role-based access control
4. **Caching** - Add response caching for queries
5. **Pagination** - Add paging to list queries
6. **API Versioning** - Support multiple API versions
7. **Background Jobs** - Add domain event handlers
8. **Distributed Tracing** - Add OpenTelemetry
9. **Rate Limiting** - Protect against abuse
10. **GraphQL** - Alternative to REST API
