# AdventureWorks Clean Architecture

A modern .NET 8 implementation of the AdventureWorks application following Clean Architecture principles, CQRS pattern with MediatR, and Minimal APIs.

## Architecture Overview

This solution follows Clean Architecture principles with four distinct layers:

### 1. Domain Layer (`AdventureWorks.Domain`)
- **Pure business logic** with no external dependencies
- Contains:
  - Entities (Product, ProductCategory, ProductSubcategory)
  - Value Objects (Money, Color)
  - Domain Events (ProductCreated, ProductPriceChanged)
  - Domain Exceptions (ProductNotFoundException, InvalidProductException)
  - Enums (ProductLine)

### 2. Application Layer (`AdventureWorks.Application`)
- **Use cases and business workflows** using CQRS pattern
- Depends only on Domain layer
- Contains:
  - CQRS Queries and Handlers (GetProductByName, GetProductsByCategory, etc.)
  - DTOs (ProductDto, ProductCategoryDto)
  - AutoMapper Profiles
  - FluentValidation Validators
  - Pipeline Behaviors (Validation, Logging, Performance, Exception Handling)
  - Application Interfaces (IApplicationDbContext, IDateTime)

### 3. Infrastructure Layer (`AdventureWorks.Infrastructure`)
- **Data access and external services**
- Depends on Application layer
- Contains:
  - Entity Framework Core DbContext
  - Entity Configurations (Fluent API)
  - Database Interceptors (Audit, Domain Events)
  - Infrastructure Services (DateTimeService)
  - Database Migrations

### 4. Web Layer (`AdventureWorks.Web`)
- **API presentation using Minimal APIs**
- Depends on Application and Infrastructure layers
- Contains:
  - Endpoint Groups (Products, ProductCategories)
  - Exception Handling Middleware
  - Swagger/OpenAPI Configuration
  - Health Checks

## Technology Stack

- **.NET 8.0**
- **Entity Framework Core 8.0** (SQL Server)
- **MediatR 12.2.0** (CQRS implementation)
- **AutoMapper 12.0.1** (Object mapping)
- **FluentValidation 11.9.0** (Validation)
- **Swagger/OpenAPI** (API documentation)
- **xUnit, Shouldly** (Testing)

## Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server (or update connection string for your database)

### Configuration

Update the connection string in `AdventureWorks.Web/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=CYCLE_STORE;User Id=YOUR_USER;Password=YOUR_PASSWORD;MultipleActiveResultSets=True;TrustServerCertificate=True"
  }
}
```

### Running the Application

1. **Build the solution:**
   ```bash
   dotnet build
   ```

2. **Run the Web API:**
   ```bash
   dotnet run --project AdventureWorks.Web
   ```

3. **Access Swagger UI:**
   - Navigate to: `https://localhost:5001/api`

4. **Health Check:**
   - Navigate to: `https://localhost:5001/health`

## API Endpoints

### Products
- `GET /api/products/{name}` - Get product by name
- `GET /api/products/category/{categoryName}` - Get products by category
- `GET /api/products/id/{id}` - Get product by ID

### Categories
- `GET /api/categories` - Get all product categories
- `GET /api/categories/{name}` - Get category by name

## Adding New Features

### Adding a New Query

1. **Create Query in Application Layer:**
   ```csharp
   // Application/Features/Products/Queries/GetProductsByPrice/GetProductsByPriceQuery.cs
   public record GetProductsByPriceQuery(decimal MinPrice, decimal MaxPrice) 
       : IRequest<List<ProductDto>>;
   ```

2. **Create Query Handler:**
   ```csharp
   // Application/Features/Products/Queries/GetProductsByPrice/GetProductsByPriceQueryHandler.cs
   public class GetProductsByPriceQueryHandler 
       : IRequestHandler<GetProductsByPriceQuery, List<ProductDto>>
   {
       private readonly IApplicationDbContext _context;
       private readonly IMapper _mapper;

       public async Task<List<ProductDto>> Handle(
           GetProductsByPriceQuery request, 
           CancellationToken cancellationToken)
       {
           return await _context.Products
               .Where(p => p.ListPrice >= request.MinPrice && p.ListPrice <= request.MaxPrice)
               .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
               .ToListAsync(cancellationToken);
       }
   }
   ```

3. **Create Validator (optional):**
   ```csharp
   public class GetProductsByPriceQueryValidator 
       : AbstractValidator<GetProductsByPriceQuery>
   {
       public GetProductsByPriceQueryValidator()
       {
           RuleFor(x => x.MinPrice).GreaterThanOrEqualTo(0);
           RuleFor(x => x.MaxPrice).GreaterThan(x => x.MinPrice);
       }
   }
   ```

4. **Add Endpoint in Web Layer:**
   ```csharp
   // In ProductsEndpoints.cs
   group.MapGet("/price", async (decimal min, decimal max, ISender sender) =>
   {
       var query = new GetProductsByPriceQuery(min, max);
       var result = await sender.Send(query);
       return TypedResults.Ok(result);
   });
   ```

## Project Structure

```
AdventureWorks/
├── AdventureWorks.Domain/
│   ├── Entities/
│   ├── ValueObjects/
│   ├── Events/
│   ├── Exceptions/
│   └── Enums/
├── AdventureWorks.Application/
│   ├── Features/
│   │   ├── Products/
│   │   │   └── Queries/
│   │   └── ProductCategories/
│   │       └── Queries/
│   └── Common/
│       ├── Behaviours/
│       ├── Interfaces/
│       ├── Mappings/
│       ├── Models/
│       └── Exceptions/
├── AdventureWorks.Infrastructure/
│   ├── Data/
│   │   ├── Configurations/
│   │   └── Interceptors/
│   └── Services/
├── AdventureWorks.Web/
│   ├── Endpoints/
│   │   ├── Products/
│   │   └── ProductCategories/
│   └── Infrastructure/
└── AdventureWorks.Domain.UnitTests/
    ├── Entities/
    └── ValueObjects/
```

## Testing

Run all tests:
```bash
dotnet test
```

Run specific test project:
```bash
dotnet test AdventureWorks.Domain.UnitTests
```

## Clean Architecture Principles

1. **Dependency Rule:** Dependencies flow inward. Outer layers depend on inner layers, never the reverse.
2. **Domain Layer:** Pure business logic, no dependencies on infrastructure or frameworks.
3. **Application Layer:** Use cases and workflows, depends only on Domain.
4. **Infrastructure Layer:** External concerns (database, file system), depends on Application.
5. **Web Layer:** Presentation and API, depends on Application and Infrastructure.

## Cross-Cutting Concerns

All requests automatically flow through pipeline behaviors:
1. **UnhandledExceptionBehaviour** - Catches and logs all exceptions
2. **PerformanceBehaviour** - Measures execution time, warns if > 500ms
3. **LoggingBehaviour** - Logs request/response for audit trail
4. **ValidationBehaviour** - Validates requests using FluentValidation

## Migration Notes

This application was migrated from:
- **Legacy:** ASP.NET MVC Framework 4.5 with Entity Framework 5.0
- **Modern:** ASP.NET Core 8.0 with Clean Architecture and EF Core 8.0

The legacy code is preserved in the `AdventureWorksMVC` folder for reference.

## License

MIT License - See LICENSE file for details.
