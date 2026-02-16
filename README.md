# AdventureWorks Clean Architecture

A modern .NET 8.0 implementation of the AdventureWorks product catalog following Clean Architecture principles with CQRS, MediatR, and Minimal APIs.

## Architecture Overview

This solution follows Clean Architecture with four distinct layers:

### Domain Layer (`AdventureWorks.Domain`)
- **No dependencies** - Pure business logic
- Contains: Entities, Value Objects, Domain Events, Domain Exceptions
- Entities: `Product`, `ProductCategory`, `ProductSubcategory`
- All entities inherit from `BaseAuditableEntity` with audit trail support

### Application Layer (`AdventureWorks.Application`)
- **Depends only on Domain**
- Contains: CQRS Commands/Queries, Pipeline Behaviors, DTOs, Validators
- Implements MediatR for CQRS pattern
- Pipeline Behaviors: Validation, Logging, Performance, Exception Handling
- FluentValidation for input validation
- AutoMapper for entity-to-DTO mapping

### Infrastructure Layer (`AdventureWorks.Infrastructure`)
- **Depends on Application**
- Contains: EF Core DbContext, Entity Configurations, Interceptors
- Entity Framework Core 8.0 with SQL Server
- Fluent API entity configurations (no attributes in domain)
- Interceptors for audit fields and domain event dispatching
- Health checks for database connectivity

### Web Layer (`AdventureWorks.Web`)
- **Depends on Application and Infrastructure**
- ASP.NET Core Minimal APIs
- Endpoint groups for organized API structure
- Swagger/OpenAPI documentation at `/api`
- Global exception handling with ProblemDetails (RFC 7807)
- Health check endpoint at `/health`

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- SQL Server (LocalDB or full instance)

### Running the Application

```bash
# Build the solution
dotnet build AdventureWorks.sln

# Run the web application
dotnet run --project src/AdventureWorks.Web

# Access Swagger UI
# Navigate to: https://localhost:5001/api
```

### Running Tests

```bash
# Run all tests
dotnet test AdventureWorks.sln

# Run specific test project
dotnet test tests/AdventureWorks.Domain.UnitTests
```

## API Endpoints

### Product Categories
- `GET /api/product-categories` - Get all product categories
- `GET /api/product-categories/by-name/{name}` - Get category by name

### Product Subcategories
- `GET /api/product-subcategories/by-name/{name}` - Get subcategory by name

### Products
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products/by-name/{name}` - Get product by name
- `GET /api/products/by-category/{subcategoryId}` - Get products by subcategory
- `GET /api/products/{subcategoryId}/colors` - Get distinct colors for subcategory
- `GET /api/products/{subcategoryId}/weights` - Get distinct weights for subcategory
- `GET /api/products/{subcategoryId}/sizes` - Get distinct sizes for subcategory

### Health
- `GET /health` - Application health status

## Configuration

Update `appsettings.json` with your database connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CYCLE_STORE;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

## Project Structure

```
AdventureWorks/
├── src/
│   ├── AdventureWorks.Domain/          # Pure business logic (no dependencies)
│   ├── AdventureWorks.Application/     # CQRS, behaviors (depends on Domain)
│   ├── AdventureWorks.Infrastructure/  # EF Core, data access (depends on Application)
│   └── AdventureWorks.Web/            # Minimal APIs (depends on Application & Infrastructure)
└── tests/
    ├── AdventureWorks.Domain.UnitTests/
    ├── AdventureWorks.Application.UnitTests/
    └── AdventureWorks.Infrastructure.IntegrationTests/
```

## Key Technologies

- **.NET 8.0** - Target framework
- **Entity Framework Core 8.0** - Data access
- **MediatR 12.x** - CQRS implementation
- **FluentValidation 11.x** - Input validation
- **AutoMapper 12.x** - Object mapping
- **Swashbuckle 6.x** - OpenAPI/Swagger
- **NUnit 4.x** - Testing framework

## Clean Architecture Principles

1. **Dependency Rule**: Dependencies point inward (Web → Infrastructure → Application → Domain)
2. **Domain Independence**: Domain has no external dependencies
3. **Testability**: Each layer can be tested independently
4. **Separation of Concerns**: Each layer has a single, well-defined responsibility
5. **CQRS**: Separate read (queries) and write (commands) operations

## Adding New Features

### Add a New Query

1. Create query record in `Application/Features/{Entity}/Queries/{QueryName}/`
2. Implement `IRequest<TResponse>` interface
3. Create handler implementing `IRequestHandler<TQuery, TResult>`
4. Add validator if needed (implements `AbstractValidator<TQuery>`)
5. Create endpoint in appropriate endpoint group class

### Add a New Command

1. Create command record in `Application/Features/{Entity}/Commands/{CommandName}/`
2. Implement `IRequest<TResponse>` interface
3. Create handler with business logic
4. Add validator for input validation
5. Create endpoint to dispatch the command

## License

This project is licensed under the MIT License.
