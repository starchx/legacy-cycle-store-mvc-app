# AdventureWorks Clean Architecture Solution

## Overview

This solution demonstrates Clean Architecture principles applied to a .NET 10 application. The architecture separates concerns into four distinct layers with clear dependency rules, implementing CQRS pattern using MediatR for all business operations.

## Architecture Layers

### Domain Layer (`AdventureWorks.Domain`)
**Dependencies:** None

The innermost layer containing enterprise business logic and types:
- **Entities**: Core business objects (Product, ProductCategory, ProductSubcategory)
- **Value Objects**: Immutable objects defined by their values (ProductColor)
- **Domain Events**: Significant business occurrences (ProductCreatedEvent)
- **Exceptions**: Domain-specific exceptions
- **Common**: Base classes for entities and value objects

**Key Principle:** No dependencies on other layers or frameworks. Pure domain logic only.

### Application Layer (`AdventureWorks.Application`)
**Dependencies:** Domain only

Contains application business logic and orchestration:
- **Features**: Organized by entity with CQRS Commands and Queries
  - Commands: Write operations (Create, Update, Delete)
  - Queries: Read operations with DTOs
- **Common/Behaviours**: MediatR pipeline behaviors (Validation, Logging, Performance, Exception Handling)
- **Common/Interfaces**: Abstractions for infrastructure (IApplicationDbContext)
- **Common/Exceptions**: Application-specific exceptions
- **Common/Mappings**: AutoMapper profiles
- **Common/Models**: Shared models (PaginatedList)

**Key Principle:** Defines interfaces, infrastructure implements them. All use cases as commands/queries.

### Infrastructure Layer (`AdventureWorks.Infrastructure`)
**Dependencies:** Application

Implements external concerns:
- **Data**: Entity Framework Core DbContext and configurations
- **Data/Configurations**: Fluent API entity configurations
- **Data/Interceptors**: SaveChanges interceptors for audit and domain events
- **Database**: PostgreSQL with Entity Framework Core 9

**Key Principle:** Implements abstractions defined in Application layer. Knows about database and external services.

### Web Layer (`AdventureWorks.Web`)
**Dependencies:** Application, Infrastructure

Presentation layer with API endpoints:
- **Endpoints**: Minimal API endpoint groups
- **Program.cs**: Application configuration and startup
- **Infrastructure**: Web-specific middleware and extensions

**Key Principle:** Thin layer dispatching commands/queries through MediatR. No business logic.

## Dependency Rules

```
Web ───────────────┐
                   ├──> Application ──> Domain
Infrastructure ────┘
```

- Domain depends on nothing
- Application depends only on Domain
- Infrastructure depends on Application
- Web depends on Application and Infrastructure

## CQRS Pattern

All business operations implemented as:
- **Commands** (IRequest<TResult>): Write operations returning result
- **Queries** (IRequest<TResult>): Read operations returning data

Example Command:
```csharp
public record CreateProductCommand : IRequest<int>
{
    public string Name { get; init; }
    // ... properties
}

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Create product, raise domain events, save
    }
}
```

Example Query:
```csharp
public record GetProductByNameQuery(string Name) : IRequest<ProductDto?>;

public class GetProductByNameQueryHandler : IRequestHandler<GetProductByNameQuery, ProductDto?>
{
    public async Task<ProductDto?> Handle(GetProductByNameQuery request, CancellationToken cancellationToken)
    {
        // Query database, map to DTO, return
    }
}
```

## Cross-Cutting Concerns

Implemented as MediatR Pipeline Behaviors (execute in order):
1. **UnhandledExceptionBehaviour**: Catches and logs all exceptions
2. **ValidationBehaviour**: Runs FluentValidation validators, throws ValidationException if failures
3. **LoggingBehaviour**: Logs all requests and responses
4. **PerformanceBehaviour**: Logs warnings for operations > 500ms

## API Endpoints

### Products
- `GET /api/products?subcategoryId={id}&pageNumber=1&pageSize=10` - Get products by category with pagination
- `GET /api/products/by-name/{name}` - Get product by name
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

### Product Categories
- `GET /api/categories` - Get all categories with subcategories
- `GET /api/categories/by-name/{name}` - Get category by name

### Health Check
- `GET /health` - Application health status

### API Documentation
- Swagger UI available at `/swagger` in development
- OpenAPI specification at `/swagger/v1/swagger.json`

## Getting Started

### Prerequisites
- .NET 10.0 SDK
- Docker and Docker Compose
- PostgreSQL (via Docker, recommended)

### Quick Start with Docker

The easiest way to get started is using Docker Compose to run PostgreSQL locally.

#### Step 1: Start PostgreSQL Container

From the project root directory:

```bash
docker-compose up -d
```

This will:
- Start a PostgreSQL 16 container named `adventureworks-db`
- Create the `AdventureWorks_Dev` database
- Expose PostgreSQL on `localhost:5432`
- Persist data in a Docker volume

Verify the container is running:

```bash
docker-compose ps
```

#### Step 2: Run the Application in Development Mode

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/AdventureWorks.Web
```

The application will:
- Load development configuration from `appsettings.Development.json`
- Connect to the PostgreSQL container
- Automatically run database migrations
- Seed sample data (categories, subcategories, and products)
- Start the API server at `http://localhost:5000`

#### Step 3: Access the Application

- **Swagger UI**: http://localhost:5000/swagger
- **Health Check**: http://localhost:5000/health
- **API Base**: http://localhost:5000/api

#### Step 4: Test the API

Get products by subcategory:

```bash
curl http://localhost:5000/api/products?subcategoryId=1&pageNumber=1&pageSize=10
```

Get all categories:

```bash
curl http://localhost:5000/api/categories
```

### Docker Cleanup

Stop the containers:

```bash
docker-compose down
```

Stop and remove all data:

```bash
docker-compose down -v
```

View PostgreSQL logs:

```bash
docker-compose logs -f postgres
```

Connect to PostgreSQL directly:

```bash
docker exec -it adventureworks-db psql -U postgres -d AdventureWorks_Dev
```

### Manual Database Setup (Without Docker)

If you prefer to use an existing PostgreSQL installation:

#### Configuration

Update `appsettings.Development.json` connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=AdventureWorks_Dev;Username=your_user;Password=your_password"
  }
}
```

#### Running the Application

```bash
# Restore packages
dotnet restore AdventureWorks.slnx

# Build solution
dotnet build AdventureWorks.slnx

# Run Web API in development mode
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/AdventureWorks.Web

# Application will be available at http://localhost:5000
# Swagger UI at http://localhost:5000/swagger
```

**Note:** In development mode, database is automatically migrated and seeded on application startup.

### Database Migration (Manual)

If you need to manually manage migrations:

```bash
# Add migration
dotnet ef migrations add InitialCreate --project src/AdventureWorks.Infrastructure --startup-project src/AdventureWorks.Web

# Update database
dotnet ef database update --project src/AdventureWorks.Infrastructure --startup-project src/AdventureWorks.Web
```

### Configuration

Update `appsettings.json` connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=AdventureWorks;Username=your_user;Password=your_password"
  }
}
```

### Running the Application

```bash
# Restore packages
dotnet restore

# Build solution
dotnet build

# Run Web API
dotnet run --project src/AdventureWorks.Web

# Application will be available at https://localhost:5001
# Swagger UI at https://localhost:5001/swagger
```

### Database Migration

```bash
# Add migration
dotnet ef migrations add InitialCreate --project src/AdventureWorks.Infrastructure --startup-project src/AdventureWorks.Web

# Update database
dotnet ef database update --project src/AdventureWorks.Infrastructure --startup-project src/AdventureWorks.Web
```

**Note:** In development mode, database is automatically migrated and seeded on application startup.

## Key Features

- ✅ Clean Architecture with proper dependency inversion
- ✅ CQRS pattern with MediatR
- ✅ Validation with FluentValidation
- ✅ Automated validation through pipeline behaviors
- ✅ Domain events with automatic dispatching
- ✅ Audit trail with automatic timestamp updates
- ✅ Performance monitoring
- ✅ Comprehensive logging
- ✅ Entity Framework Core with code-first approach
- ✅ Minimal API with strongly-typed endpoints
- ✅ OpenAPI/Swagger documentation
- ✅ Health checks
- ✅ Pagination support

## Testing Strategy

(Test projects to be added in subsequent steps)

- **Domain.UnitTests**: Test entities, value objects, business rules
- **Application.UnitTests**: Test handlers with mocked dependencies
- **Application.FunctionalTests**: Test complete use case flows with behaviors
- **Infrastructure.IntegrationTests**: Test database operations with test database
- **Web.AcceptanceTests**: Test API endpoints end-to-end

## License

[Original License from AdventureWorks Sample]
