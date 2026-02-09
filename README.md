# AdventureWorks - Clean Architecture

A modern .NET 10.0 application implementing Clean Architecture principles with CQRS, MediatR, and Entity Framework Core.

## Architecture Overview

This solution follows Clean Architecture principles with four distinct layers:

### Domain Layer (`AdventureWorks.Domain`)
- **Pure business logic** with no external dependencies
- Contains entities, value objects, domain events, and domain exceptions
- Entities use proper encapsulation with private setters and factory methods
- Domain events for significant business occurrences

### Application Layer (`AdventureWorks.Application`)
- **Use cases and business workflows** using CQRS pattern with MediatR
- Commands for write operations, Queries for read operations
- AutoMapper for entity-to-DTO mapping
- FluentValidation for input validation
- Pipeline behaviors for cross-cutting concerns:
  - ValidationBehaviour: Automatic request validation
  - UnhandledExceptionBehaviour: Global exception handling
  - PerformanceBehaviour: Performance monitoring (logs operations > 500ms)
  - LoggingBehaviour: Request/response logging

### Infrastructure Layer (`AdventureWorks.Infrastructure`)
- **Data access** with Entity Framework Core and SQL Server
- ApplicationDbContext implementing IApplicationDbContext
- Entity configurations using Fluent API (no attributes in domain)
- Interceptors for audit trails and domain event dispatching
- Database migrations for schema management

### Web Layer (`AdventureWorks.Web`)
- **Minimal API endpoints** organized by feature
- Strongly-typed responses using TypedResults
- Custom exception handler mapping to ProblemDetails
- Swagger/OpenAPI documentation
- Health checks for monitoring

## Technology Stack

- **.NET 10.0**
- **Entity Framework Core 10.0** (SQL Server provider)
- **MediatR 12.4** for CQRS implementation
- **AutoMapper 13.0** for object mapping
- **FluentValidation 11.11** for validation
- **Swashbuckle** for API documentation
- **xUnit** for testing

## Getting Started

### Prerequisites
- .NET 10.0 SDK
- SQL Server or SQL Server LocalDB

### Running the Application

1. **Clone the repository**
   ```bash
   git clone [repository-url]
   cd AdventureWorks
   ```

2. **Update connection string**
   
   Edit `src/AdventureWorks.Web/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AdventureWorks;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

3. **Run database migrations**
   ```bash
   cd src/AdventureWorks.Infrastructure
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   cd ../AdventureWorks.Web
   dotnet run
   ```

5. **Access Swagger UI**
   
   Navigate to https://localhost:5001/swagger

## Project Structure

```
AdventureWorks/
├── src/
│   ├── AdventureWorks.Domain/          # Domain entities, events, exceptions
│   │   ├── Entities/
│   │   ├── Events/
│   │   ├── Exceptions/
│   │   └── Enums/
│   ├── AdventureWorks.Application/     # Use cases (CQRS)
│   │   ├── Features/
│   │   │   ├── Products/
│   │   │   └── ProductCategories/
│   │   └── Common/
│   │       ├── Behaviours/             # Pipeline behaviors
│   │       ├── Interfaces/             # Abstractions
│   │       ├── Mappings/               # AutoMapper profiles
│   │       └── Models/                 # DTOs
│   ├── AdventureWorks.Infrastructure/  # Data access
│   │   └── Data/
│   │       ├── Configurations/         # EF configurations
│   │       ├── Interceptors/           # EF interceptors
│   │       └── Migrations/             # EF migrations
│   └── AdventureWorks.Web/             # API endpoints
│       ├── Endpoints/                  # Minimal API endpoints
│       └── Infrastructure/             # Exception handling
└── tests/
    └── AdventureWorks.Domain.UnitTests/
```

## API Endpoints

### Product Categories
- `GET /api/product-categories` - Get all categories
- `GET /api/product-categories/{name}` - Get category by name

### Products
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products/by-name/{name}` - Get product by name
- `GET /api/products/by-category/{categoryId}` - Get products by category
- `GET /api/products/colors` - Get distinct product colors

### Health
- `GET /health` - Health check endpoint

## Adding New Features

### Adding a New Query

1. **Create query record** in `Application/Features/{Entity}/Queries/{QueryName}/`
   ```csharp
   public record GetEntityByIdQuery(int Id) : IRequest<EntityDto>;
   ```

2. **Create query handler**
   ```csharp
   public class GetEntityByIdQueryHandler : IRequestHandler<GetEntityByIdQuery, EntityDto>
   {
       private readonly IApplicationDbContext _context;
       private readonly IMapper _mapper;
       
       public async Task<EntityDto> Handle(GetEntityByIdQuery request, CancellationToken cancellationToken)
       {
           return await Task.FromResult(_context.Entities
               .Where(e => e.Id == request.Id)
               .ProjectTo<EntityDto>(_mapper.ConfigurationProvider)
               .FirstOrDefault());
       }
   }
   ```

3. **Add validator** (optional)
   ```csharp
   public class GetEntityByIdQueryValidator : AbstractValidator<GetEntityByIdQuery>
   {
       public GetEntityByIdQueryValidator()
       {
           RuleFor(x => x.Id).GreaterThan(0);
       }
   }
   ```

4. **Add endpoint** in `Web/Endpoints/{Entity}.cs`
   ```csharp
   group.MapGet("/{id}", async (int id, ISender sender) =>
   {
       var result = await sender.Send(new GetEntityByIdQuery(id));
       return result != null ? Results.Ok(result) : Results.NotFound();
   });
   ```

### Adding a New Command

Follow similar pattern in `Commands` folder with command, handler, and validator.

## Testing Strategy

### Domain Unit Tests
- Test entity business rules and domain logic
- No external dependencies

### Application Unit Tests
- Test handlers with mocked dependencies
- Verify query/command logic in isolation

### Integration Tests
- Test database operations with actual DbContext
- Verify entity configurations and relationships

### Acceptance Tests
- Test complete HTTP request/response flows
- Use WebApplicationFactory for in-memory testing

## Running Tests

```bash
# Run all tests
dotnet test

# Run specific test project
dotnet test tests/AdventureWorks.Domain.UnitTests

# Run with coverage
dotnet test /p:CollectCoverage=true
```

## Database Migrations

### Add Migration
```bash
cd src/AdventureWorks.Infrastructure
dotnet ef migrations add MigrationName
```

### Update Database
```bash
dotnet ef database update
```

### Remove Last Migration
```bash
dotnet ef migrations remove
```

## Key Design Decisions

1. **IQueryable vs DbSet**: Application layer uses `IQueryable<T>` instead of `DbSet<T>` to avoid direct EF Core dependency
2. **Pipeline Behaviors**: Cross-cutting concerns handled automatically for all requests
3. **Domain Events**: Used for decoupling domain logic and side effects
4. **Minimal APIs**: Lightweight, performant alternative to traditional controllers
5. **Central Package Management**: Version management in `Directory.Packages.props`

## Contributing

1. Follow the existing architecture patterns
2. Add tests for new features
3. Run `dotnet test` before committing
4. Update documentation for significant changes

## License

[Your License Here]

## Authors

AdventureWorks Clean Architecture Transformation Team
