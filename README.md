# AdventureWorks Clean Architecture

A modern .NET application demonstrating Clean Architecture principles with CQRS pattern, using Entity Framework Core and Minimal APIs.

## Architecture Overview

This solution follows the Clean Architecture pattern with four distinct layers:

### 1. Domain Layer (`AdventureWorks.Domain`)
- **Purpose**: Contains the core business logic and domain entities
- **Dependencies**: None (pure domain logic)
- **Contents**:
  - Entities (Product, ProductCategory, ProductSubcategory)
  - Value Objects (ProductColor)
  - Domain Events (ProductCreated, ProductUpdated)
  - Domain Exceptions
  - Business Rules

### 2. Application Layer (`AdventureWorks.Application`)
- **Purpose**: Contains application business logic and use cases
- **Dependencies**: Domain layer only
- **Contents**:
  - CQRS Commands and Queries using MediatR
  - DTOs for data transfer
  - AutoMapper profiles for entity-DTO mapping
  - FluentValidation validators
  - Pipeline behaviors (Validation, Logging, Performance, Exception Handling)
  - Application interfaces (IApplicationDbContext, IDateTime)

### 3. Infrastructure Layer (`AdventureWorks.Infrastructure`)
- **Purpose**: Implements data access and external concerns
- **Dependencies**: Application layer (and transitively Domain)
- **Contents**:
  - Entity Framework Core DbContext
  - Entity configurations using Fluent API
  - Database interceptors (Auditing, Domain Events)
  - Repository implementations
  - External service implementations

### 4. Web Layer (`AdventureWorks.Web`)
- **Purpose**: API presentation layer with Minimal APIs
- **Dependencies**: Application and Infrastructure layers
- **Contents**:
  - Minimal API endpoints organized by feature
  - Exception handling middleware
  - Swagger/OpenAPI configuration
  - Program.cs with dependency injection setup

## Technology Stack

- **.NET 10.0** - Framework
- **Entity Framework Core 10.0** - ORM
- **MediatR 14.0** - CQRS pattern implementation
- **FluentValidation 12.1** - Request validation
- **AutoMapper 12.0** - Object mapping
- **NSwag 14.6** - OpenAPI documentation
- **xUnit** - Unit testing
- **FluentAssertions** - Test assertions
- **Moq** - Mocking framework

## Getting Started

### Prerequisites
- .NET 10.0 SDK or later
- SQL Server (LocalDB or full installation)

### Running the Application

1. **Clone the repository**
2. **Update connection string** in `appsettings.Development.json`
3. **Run migrations** (auto-applied on startup in Development)
4. **Start the application**:
   ```bash
   dotnet run --project AdventureWorks.Web
   ```
5. **Access Swagger UI**: Navigate to `https://localhost:{port}/swagger`

### Running Tests

```bash
# Run all tests
dotnet test

# Run specific test project
dotnet test AdventureWorks.Domain.UnitTests
dotnet test AdventureWorks.Application.UnitTests
```

## Project Structure

```
AdventureWorks/
├── AdventureWorks.Domain/              # Domain layer
│   ├── Common/                         # Base entities and interfaces
│   ├── Entities/                       # Domain entities
│   ├── ValueObjects/                   # Value objects
│   ├── Events/                         # Domain events
│   ├── Exceptions/                     # Domain exceptions
│   └── Enums/                          # Domain enumerations
├── AdventureWorks.Application/         # Application layer
│   ├── Common/
│   │   ├── Behaviours/                 # MediatR pipeline behaviors
│   │   ├── Interfaces/                 # Application interfaces
│   │   ├── Mappings/                   # AutoMapper profiles
│   │   ├── Models/                     # DTOs
│   │   └── Exceptions/                 # Application exceptions
│   └── Features/                       # Use cases by feature
│       ├── Products/
│       │   ├── Commands/               # Write operations
│       │   └── Queries/                # Read operations
│       └── Categories/
│           └── Queries/
├── AdventureWorks.Infrastructure/      # Infrastructure layer
│   ├── Data/
│   │   ├── Configurations/             # EF Core entity configurations
│   │   ├── Interceptors/               # EF Core interceptors
│   │   └── Migrations/                 # Database migrations
│   └── Services/                       # Service implementations
├── AdventureWorks.Web/                 # Presentation layer
│   ├── Endpoints/                      # Minimal API endpoints
│   ├── Infrastructure/                 # Middleware and handlers
│   └── Extensions/                     # Extension methods
└── Tests/
    ├── AdventureWorks.Domain.UnitTests/
    └── AdventureWorks.Application.UnitTests/
```

## API Endpoints

### Products
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products/name/{name}` - Get product by name
- `GET /api/products/category/{categoryId}` - Get products by category
- `GET /api/products/colors/{categoryId}` - Get available colors
- `GET /api/products/sizes/{categoryId}` - Get available sizes
- `GET /api/products/weights/{categoryId}` - Get available weights
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

### Categories
- `GET /api/categories` - Get all categories
- `GET /api/categories/name/{name}` - Get category by name
- `GET /api/categories/subcategories/name/{name}` - Get subcategory by name

### Health
- `GET /health` - Health check endpoint

## Adding a New Feature

To add a new feature following Clean Architecture principles:

1. **Domain Layer**: Create entity and domain events
2. **Application Layer**: 
   - Create command/query classes
   - Implement handlers
   - Add validators
   - Create DTOs
3. **Infrastructure Layer**: Add entity configuration if needed
4. **Web Layer**: Create endpoint group class
5. **Tests**: Add unit tests for handlers and domain logic

## Design Patterns

- **Clean Architecture**: Separation of concerns with dependency inversion
- **CQRS**: Separate read and write operations
- **Mediator Pattern**: Decoupled request handling via MediatR
- **Repository Pattern**: Abstracted through IApplicationDbContext
- **Unit of Work**: Implemented via DbContext
- **Pipeline Behavior**: Cross-cutting concerns as MediatR behaviors

## Cross-Cutting Concerns

Implemented as MediatR pipeline behaviors:
- **Validation**: Automatic validation before handler execution
- **Logging**: Request logging for audit trail
- **Performance Monitoring**: Logs slow requests (>500ms)
- **Exception Handling**: Global exception catching and logging

## Database

The application uses Entity Framework Core with SQL Server. Database schema is created using code-first migrations.

### Seeded Data
On first run in Development environment:
- 4 Product Categories (Bikes, Components, Clothing, Accessories)
- 6 Product Subcategories

## Testing Strategy

- **Domain Unit Tests**: Test business logic and domain rules
- **Application Unit Tests**: Test handlers with mocked dependencies
- **Integration Tests**: Test database operations (planned)
- **Functional Tests**: Test complete HTTP flows (planned)

## License

This project demonstrates Clean Architecture principles and is available for learning purposes.
