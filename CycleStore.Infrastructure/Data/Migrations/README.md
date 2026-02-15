# Database Migrations

This directory contains Entity Framework Core migrations for the CycleStore database.

## Migration Strategy: Database-First to Code-First Transition

This project has been migrated from Entity Framework Database-First (EDMX) to EF Core Code-First approach.

### Initial Migration (Baseline)

**Migration:** `20250101000000_InitialCreate`

**IMPORTANT:** This is a baseline migration that represents the existing database schema. It should **NOT** be applied to the production database as the tables already exist.

The initial migration was created to:
1. Establish a starting point for future schema changes
2. Enable code-first migrations going forward
3. Document the current database structure in code

**For New Environments:** If deploying to a brand new database, this migration can be applied to create the initial schema.

**For Existing Databases:** The migration history must be manually inserted without executing the migration:

```sql
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES ('20250101000000_InitialCreate', '8.0.0');
```

This tells EF Core that the migration has already been applied, preventing it from trying to create existing tables.

## Generating Migrations

To generate a new migration, run the following command from the solution root:

```bash
dotnet ef migrations add <MigrationName> \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --context CycleStoreDbContext \
  --output-dir Data/Migrations
```

**Example:**
```bash
dotnet ef migrations add AddProductReviewsTable \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --context CycleStoreDbContext \
  --output-dir Data/Migrations
```

## Applying Migrations

### Development Environment

Migrations are applied automatically on application startup via the `DatabaseInitializer` class.

### Manual Migration Application

You can apply migrations manually using the following command:

```bash
dotnet ef database update \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --context CycleStoreDbContext
```

### Production Environment

For production deployments, migrations should be applied using SQL scripts to maintain full control and enable review:

```bash
# Generate SQL script for all pending migrations
dotnet ef migrations script \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --context CycleStoreDbContext \
  --output migration.sql
```

```bash
# Generate SQL script from a specific migration to latest
dotnet ef migrations script <FromMigration> \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --context CycleStoreDbContext \
  --output migration.sql
```

**Production Deployment Checklist:**
1. Review the generated SQL script thoroughly
2. Test the migration in a staging environment
3. Create a database backup before applying to production
4. Apply the migration during a maintenance window
5. Verify data integrity after migration
6. Keep rollback scripts ready (use `Down()` method logic)

## Reverting Migrations

To remove the last migration (if not yet applied to database):

```bash
dotnet ef migrations remove \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --context CycleStoreDbContext
```

To rollback to a specific migration in the database:

```bash
dotnet ef database update <MigrationName> \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --context CycleStoreDbContext
```

## Current Database Schema

The database includes the following tables in the `Production` schema:

### Product
- Complete product catalog with specifications
- Value objects: ProductNumber, Price, ProductDimensions
- Audit fields: ModifiedDate, rowguid
- Unique constraints on ProductNumber and Name

### ProductCategory
- Top-level product categorization
- Audit fields: ModifiedDate, rowguid
- Unique constraint on Name

### ProductSubcategory
- Second-level product categorization
- Foreign key to ProductCategory
- Audit fields: ModifiedDate, rowguid
- Unique constraint on Name

## Migration Best Practices

1. **Always test migrations** in development and staging before production
2. **Generate SQL scripts** for production deployments
3. **Create database backups** before applying migrations
4. **Keep migrations small and focused** on single logical changes
5. **Use meaningful migration names** that describe the change
6. **Never modify existing migrations** that have been applied to any environment
7. **Use idempotent scripts** when possible (check for existence before creating)
8. **Document breaking changes** in migration comments
9. **Test rollback procedures** before deploying
10. **Use transactions** when applying multiple migrations

## CI/CD Integration

For automated deployment pipelines:

```bash
# In your CI/CD pipeline, generate the migration script
dotnet ef migrations script --idempotent \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --context CycleStoreDbContext \
  --output $(Build.ArtifactStagingDirectory)/migration.sql
```

The `--idempotent` flag generates a script that can be run multiple times safely.

## Troubleshooting

### Migration History Table
The migration history is stored in the `__EFMigrationsHistory` table. To view applied migrations:

```sql
SELECT * FROM [__EFMigrationsHistory] ORDER BY [MigrationId];
```

### Reset Migrations (Development Only)
**WARNING:** This will delete all data!

```bash
# Drop database
dotnet ef database drop --force \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web

# Recreate and apply all migrations
dotnet ef database update \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web
```

## Schema Conventions

All tables follow these conventions:
- Primary keys: `<TableName>ID` (e.g., ProductID, ProductCategoryID)
- Schema: `Production`
- Audit fields: `ModifiedDate` (datetime), `rowguid` (uniqueidentifier)
- String columns: `nvarchar` with explicit length
- Money columns: `money` type with precision (19, 4)
- Unique constraints: Named as `AK_<TableName>_<ColumnName>`
- Foreign keys: Named as `FK_<DependentTable>_<PrincipalTable>_<ForeignKeyColumn>`
