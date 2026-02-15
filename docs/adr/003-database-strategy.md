# ADR 003: Entity Framework Core with Code-First Migrations

**Date**: 2024-01-25
**Status**: Accepted
**Deciders**: Database Team, Architecture Team
**Related**: ADR 001 (Clean Architecture)

## Context

The legacy application used Entity Framework 6 with a database-first approach. For the modernized application, we needed to decide on the data access strategy that aligns with Clean Architecture principles while maintaining database compatibility.

### Requirements

- Support for SQL Server (existing database)
- Ability to version control schema changes
- Type-safe database queries
- Support for complex queries and relationships
- Performance optimization capabilities
- Compatible with Clean Architecture (no framework leakage to domain)

## Decision

We will use **Entity Framework Core 8.0** with **Code-First Migrations** as our data access strategy.

### Key Components

1. **DbContext**: `CycleStoreDbContext` in Infrastructure layer
2. **Entity Configurations**: Fluent API configurations in Infrastructure
3. **Migrations**: Code-based migrations for schema versioning
4. **Repository Pattern**: Abstract EF Core behind repository interfaces

## Architecture Integration

```
Domain Layer
  └── Interfaces/IProductRepository.cs      (Interface only, no EF Core)

Infrastructure Layer
  ├── Data/CycleStoreDbContext.cs          (EF Core DbContext)
  ├── Data/Configurations/                  (Entity configurations)
  ├── Data/Migrations/                      (EF Core migrations)
  └── Data/Repositories/ProductRepository.cs (EF Core implementation)
```

### Configuration Example

```csharp
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product", "Production");

        builder.HasKey(p => p.ProductId);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.ListPrice)
            .HasColumnType("money")
            .IsRequired();

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.ProductCategoryID)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
```

## Consequences

### Positive

- ✅ **Type Safety**: LINQ provides compile-time query validation
- ✅ **Change Tracking**: Automatic change detection and persistence
- ✅ **Migrations**: Version-controlled schema evolution
- ✅ **Relationships**: Easy navigation properties and includes
- ✅ **Performance**: Query optimization with AsNoTracking, compiled queries
- ✅ **Cross-Platform**: Works on Windows, Linux, macOS
- ✅ **Active Development**: Regular updates from Microsoft

### Negative

- ❌ **Abstraction Overhead**: Repository pattern adds layer
- ❌ **Performance**: Can be slower than raw SQL for complex queries
- ❌ **Learning Curve**: Team needs EF Core knowledge
- ❌ **Magic**: Some behaviors are implicit and can surprise developers
- ❌ **Limitations**: Some complex queries better in raw SQL

## Alternatives Considered

### 1. Dapper (Micro-ORM)

**Pros**:
- Extremely fast (close to raw ADO.NET)
- Simple and lightweight
- Full control over SQL

**Cons**:
- No change tracking
- No migrations support
- Manual mapping required
- More code for CRUD operations

**Decision**: Rejected; benefits don't outweigh loss of EF Core features

### 2. Raw ADO.NET

**Pros**:
- Maximum performance
- Complete control
- No framework dependencies

**Cons**:
- Excessive boilerplate code
- No change tracking
- No migrations
- Error-prone manual SQL
- Not compatible with Clean Architecture goals

**Decision**: Rejected; too much manual work

### 3. Database-First EF Core

**Pros**:
- DBA controls schema
- Can use existing database

**Cons**:
- Schema changes require regeneration
- Models not under version control
- Harder to test
- Less control over mappings

**Decision**: Rejected; Code-First provides better developer experience

## Implementation Guidelines

### Migration Strategy

**Creating Migrations**:
```bash
dotnet ef migrations add MigrationName \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --output-dir Data/Migrations
```

**Applying Migrations**:
```bash
# Development (automatic on startup)
AutoMigrateOnStartup = true

# Production (manual via bundle)
./efbundle --connection "ConnectionString"
```

### Performance Optimizations

1. **Read-Only Queries**:
```csharp
var products = await _context.Products
    .AsNoTracking()  // No change tracking
    .ToListAsync();
```

2. **Explicit Loading**:
```csharp
var product = await _context.Products
    .Include(p => p.Category)
    .Include(p => p.Subcategory)
    .FirstOrDefaultAsync(p => p.ProductId == id);
```

3. **Compiled Queries**:
```csharp
private static readonly Func<CycleStoreDbContext, int, Task<Product>> GetProductById =
    EF.CompileAsyncQuery((CycleStoreDbContext context, int id) =>
        context.Products.FirstOrDefault(p => p.ProductId == id));
```

4. **Batch Operations**:
```csharp
// Use AddRange for bulk inserts
_context.Products.AddRange(products);
await _context.SaveChangesAsync();
```

### Connection Resilience

```csharp
services.AddDbContext<CycleStoreDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
    }));
```

### Query Logging

```csharp
// Development: Log all queries
options.EnableSensitiveDataLogging()
       .EnableDetailedErrors()
       .LogTo(Console.WriteLine, LogLevel.Information);

// Production: Log slow queries only
options.ConfigureWarnings(warnings =>
    warnings.Log(CoreEventId.QueryExecutionTime));
```

## Repository Pattern Usage

### Interface (Domain Layer)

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

### Implementation (Infrastructure Layer)

```csharp
public class ProductRepository : IProductRepository
{
    private readonly CycleStoreDbContext _context;

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task<Product> AddAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }
}
```

## Testing Strategy

### Unit Tests (with In-Memory Database)

```csharp
var options = new DbContextOptionsBuilder<CycleStoreDbContext>()
    .UseInMemoryDatabase(databaseName: "TestDb")
    .Options;

using var context = new CycleStoreDbContext(options);
var repository = new ProductRepository(context);

// Test repository methods
```

### Integration Tests (with Test Container)

```csharp
var container = new MsSqlBuilder()
    .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
    .Build();

await container.StartAsync();

var connectionString = container.GetConnectionString();
// Use real SQL Server for integration tests
```

## Monitoring and Diagnostics

### Slow Query Detection

```csharp
services.AddDbContext<CycleStoreDbContext>(options =>
{
    options.ConfigureWarnings(warnings =>
    {
        warnings.Log((RelationalEventId.CommandExecuted, LogLevel.Warning),
                    (CoreEventId.QueryExecutionTime, LogLevel.Warning));
    });
});
```

### Query Statistics

Track in logs:
- Query execution time
- Number of database round-trips
- Rows returned
- Memory usage

## Migration from EF6

### Compatibility Considerations

- **Schema Names**: Explicitly specify schema in configurations
- **Column Types**: Map to exact SQL Server types
- **Relationships**: Configure navigation properties
- **Indexes**: Recreate all indexes from EF6

### Data Migration

No data migration needed; schema remains compatible with existing data.

## References

- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [EF Core Performance](https://docs.microsoft.com/en-us/ef/core/performance/)
- [EF Core Migrations](https://docs.microsoft.com/en-us/ef/core/managing-schemas/migrations/)

## Review

**Next Review Date**: 2025-01-25 (Annual)
**Review Criteria**: Evaluate performance, developer satisfaction, and whether alternative approach needed for specific scenarios
