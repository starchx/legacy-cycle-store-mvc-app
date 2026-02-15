# Database Migrations

This directory contains Entity Framework Core migrations for the CycleStore database.

## Generating Migrations

To generate a new migration, run the following command from the solution root:

```bash
dotnet ef migrations add <MigrationName> \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --context CycleStoreDbContext \
  --output-dir Data/Migrations
```

## Applying Migrations

Migrations are applied automatically on application startup via the `DatabaseInitializer` class.

Alternatively, you can apply migrations manually:

```bash
dotnet ef database update \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --context CycleStoreDbContext
```

## Initial Migration

The initial migration should create the following tables:
- `Production.Product` - Product catalog with full specifications
- `Production.ProductCategory` - Product categories
- `Production.ProductSubcategory` - Product subcategories with foreign keys to categories

The migration will include:
- Primary keys for all tables
- Unique indexes on ProductNumber, Name, and rowguid columns
- Foreign key relationships
- Default values for audit fields (CreatedDate, ModifiedDate, RowGuid)
- Appropriate column types (money, datetime, nvarchar, etc.)

## Schema

All tables are created in the `Production` schema following the AdventureWorks convention.
