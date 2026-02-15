# Database-First to Code-First Migration Guide

## Overview

This document describes the migration from Entity Framework Database-First (EDMX) to Entity Framework Core Code-First approach for the CycleStore application.

## Migration Summary

| Aspect | Before (Database-First) | After (Code-First) |
|--------|------------------------|-------------------|
| Entity Definition | Auto-generated from EDMX | Hand-crafted domain entities |
| Schema Management | Manual SQL scripts | EF Core Migrations |
| Database Changes | Direct SQL execution | Version-controlled migrations |
| Model Location | Business/CycleModel.edmx | CycleStore.Domain/Entities |
| Configuration | EDMX Designer | Fluent API in Infrastructure |

## What Was Removed

The following files were removed as part of the migration:

1. **EDMX Files:**
   - `Business/CycleModel.edmx` - Entity Data Model
   - `Business/CycleModel.edmx.diagram` - Visual diagram

2. **Auto-Generated Files:**
   - `Business/CycleModel.Context.cs` - DbContext class
   - `Business/CycleModel.Designer.cs` - Designer code
   - `Business/CycleModel.cs` - Entity classes

3. **T4 Templates:**
   - `Business/CycleModel.Context.tt` - Context generation template
   - `Business/CycleModel.tt` - Entity generation template

## What Was Created

### Domain Layer (CycleStore.Domain)

**Entities:**
- `Entities/Product.cs` - Product aggregate root with business logic
- `Entities/ProductCategory.cs` - Category entity
- `Entities/ProductSubcategory.cs` - Subcategory entity
- `Entities/BaseEntity.cs` - Base class with audit fields

**Value Objects:**
- `ValueObjects/ProductIdentifier.cs` - Product number with validation
- `ValueObjects/Price.cs` - Pricing with business rules
- `ValueObjects/ProductDimensions.cs` - Size and weight information

**Domain Events:**
- `Events/ProductCreatedEvent.cs`
- `Events/ProductPriceChangedEvent.cs`
- `Events/ProductDiscontinuedEvent.cs`

### Infrastructure Layer (CycleStore.Infrastructure)

**Entity Configurations:**
- `Data/Configurations/ProductConfiguration.cs` - Product mapping
- `Data/Configurations/ProductCategoryConfiguration.cs` - Category mapping
- `Data/Configurations/ProductSubcategoryConfiguration.cs` - Subcategory mapping

**Database Context:**
- `Data/CycleStoreDbContext.cs` - EF Core DbContext

**Migrations:**
- `Data/Migrations/20250101000000_InitialCreate.cs` - Baseline migration
- `Data/Migrations/CycleStoreDbContextModelSnapshot.cs` - Current model snapshot

**Scripts:**
- `Data/Migrations/Scripts/verify-schema.sql` - Schema verification
- `Data/Migrations/Scripts/apply-initial-migration-existing-db.sql` - Migration registration

## Key Improvements

### 1. Rich Domain Model
- Entities now contain business logic and validation
- Value objects encapsulate related data and rules
- Domain events enable loose coupling

### 2. Separation of Concerns
- Domain logic is independent of infrastructure
- Database configuration is separate from entities
- Clear boundaries between layers

### 3. Version Control
- All schema changes are tracked in migrations
- Easy rollback of database changes
- Team collaboration on schema evolution

### 4. Testability
- Domain entities can be tested without database
- Repository pattern enables mocking
- Clear dependencies through DI

### 5. Type Safety
- Strongly-typed value objects (ProductIdentifier, Price)
- Enum types for classifications (ProductLine, ProductClass)
- Compile-time validation of business rules

## Database Schema Mapping

### Product Table

| Database Column | Domain Property | Type | Notes |
|----------------|----------------|------|-------|
| ProductID | Product.Id | int | Primary key |
| Name | Product.Name | string(50) | Unique |
| ProductNumber | Product.ProductNumber.Value | string(25) | Value object, unique |
| MakeFlag | Product.MakeFlag | bool | Default: true |
| FinishedGoodsFlag | Product.FinishedGoodsFlag | bool | Default: true |
| Color | Product.Color | string(15) | Nullable |
| SafetyStockLevel | Product.SafetyStockLevel | short | Min: 1 |
| ReorderPoint | Product.ReorderPoint | short | Min: 1 |
| StandardCost | Product.Price.StandardCost | money | Value object |
| ListPrice | Product.Price.ListPrice | money | Value object |
| Size | Product.Dimensions.Size | string(5) | Value object |
| SizeUnitMeasureCode | Product.Dimensions.SizeUnitMeasureCode | string(3) | Value object |
| Weight | Product.Dimensions.Weight | decimal(8,2) | Value object |
| WeightUnitMeasureCode | Product.Dimensions.WeightUnitMeasureCode | string(3) | Value object |
| DaysToManufacture | Product.DaysToManufacture | int | Default: 0 |
| ProductLine | Product.ProductLine | string(2) | Enum → string |
| Class | Product.Class | string(2) | Enum → string |
| Style | Product.Style | string(2) | Enum → string |
| ProductSubcategoryID | Product.ProductSubcategoryId | int | Nullable FK |
| ProductModelID | Product.ProductModelId | int | Nullable |
| SellStartDate | Product.SellStartDate | datetime | Required |
| SellEndDate | Product.SellEndDate | datetime | Nullable |
| DiscontinuedDate | Product.DiscontinuedDate | datetime | Nullable |
| rowguid | Product.RowGuid | uniqueidentifier | From BaseEntity |
| ModifiedDate | Product.ModifiedDate | datetime | From BaseEntity |

### ProductCategory Table

| Database Column | Domain Property | Type | Notes |
|----------------|----------------|------|-------|
| ProductCategoryID | ProductCategory.Id | int | Primary key |
| Name | ProductCategory.Name | string(50) | Unique |
| rowguid | ProductCategory.RowGuid | uniqueidentifier | From BaseEntity |
| ModifiedDate | ProductCategory.ModifiedDate | datetime | From BaseEntity |

### ProductSubcategory Table

| Database Column | Domain Property | Type | Notes |
|----------------|----------------|------|-------|
| ProductSubcategoryID | ProductSubcategory.Id | int | Primary key |
| Name | ProductSubcategory.Name | string(50) | Unique |
| ProductCategoryID | ProductSubcategory.ProductCategoryId | int | FK to ProductCategory |
| rowguid | ProductSubcategory.RowGuid | uniqueidentifier | From BaseEntity |
| ModifiedDate | ProductSubcategory.ModifiedDate | datetime | From BaseEntity |

## Migration Process for Different Environments

### Development Environment

1. **Pull latest code** with migration files
2. **Run verification** (optional):
   ```bash
   sqlcmd -S localhost -d CYCLE_STORE -E -i verify-schema.sql
   ```
3. **Register migration**:
   ```bash
   sqlcmd -S localhost -d CYCLE_STORE -E -i apply-initial-migration-existing-db.sql
   ```
4. **Verify application** still works

### Staging Environment

1. **Create database backup**:
   ```sql
   BACKUP DATABASE [CYCLE_STORE] TO DISK = 'CYCLE_STORE_Backup.bak'
   ```
2. **Run verification**:
   ```bash
   sqlcmd -S staging-server -d CYCLE_STORE -U user -P pass -i verify-schema.sql
   ```
3. **Review verification output** - all checks should pass
4. **Register migration**:
   ```bash
   sqlcmd -S staging-server -d CYCLE_STORE -U user -P pass -i apply-initial-migration-existing-db.sql
   ```
5. **Deploy application** with new code
6. **Run integration tests**
7. **Verify functionality**

### Production Environment

**Pre-Deployment Checklist:**
- [ ] Staging migration successful
- [ ] Full database backup completed
- [ ] Migration window scheduled
- [ ] Rollback plan documented
- [ ] Stakeholders notified

**Deployment Steps:**

1. **Create full backup**:
   ```sql
   BACKUP DATABASE [CYCLE_STORE]
   TO DISK = 'CYCLE_STORE_PreCodeFirst_YYYYMMDD.bak'
   WITH FORMAT, INIT, COMPRESSION,
   NAME = 'Full Backup Before Code-First Migration';
   ```

2. **Verify backup**:
   ```sql
   RESTORE VERIFYONLY
   FROM DISK = 'CYCLE_STORE_PreCodeFirst_YYYYMMDD.bak';
   ```

3. **Run verification script**:
   ```bash
   sqlcmd -S prod-server -d CYCLE_STORE -U user -P pass -i verify-schema.sql > verification-results.txt
   ```

4. **Review verification results** - ensure all required objects exist

5. **Enable maintenance mode** on application

6. **Register migration**:
   ```bash
   sqlcmd -S prod-server -d CYCLE_STORE -U user -P pass -i apply-initial-migration-existing-db.sql
   ```

7. **Verify migration registration**:
   ```sql
   SELECT * FROM [__EFMigrationsHistory];
   ```

8. **Deploy new application** version

9. **Disable maintenance mode**

10. **Monitor application logs** for errors

11. **Verify critical functionality**:
    - Data retrieval
    - Data updates
    - Performance metrics

**Post-Deployment:**
- Monitor for 24-48 hours
- Review error logs daily
- Keep backup for 30 days minimum

## Rollback Procedures

### If Migration Registration Fails

```sql
-- Remove the failed migration entry
DELETE FROM [__EFMigrationsHistory]
WHERE [MigrationId] = N'20250101000000_InitialCreate';

-- Drop migration history table if needed
DROP TABLE [__EFMigrationsHistory];
```

### If Application Fails After Deployment

**Option 1: Hotfix**
1. Identify and fix the code issue
2. Deploy hotfix

**Option 2: Rollback Application**
1. Restore previous application version
2. Remove migration registration:
   ```sql
   DELETE FROM [__EFMigrationsHistory]
   WHERE [MigrationId] = N'20250101000000_InitialCreate';
   ```

**Option 3: Full Database Restore** (Last resort)
1. Enable maintenance mode
2. Restore database from backup
3. Deploy previous application version
4. Verify functionality
5. Disable maintenance mode

## Future Schema Changes

After the initial migration is registered, all schema changes should be managed through EF Core migrations:

### Creating a New Migration

```bash
# 1. Make changes to domain entities or configurations
# 2. Generate migration
dotnet ef migrations add AddProductReviews \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --context CycleStoreDbContext \
  --output-dir Data/Migrations

# 3. Review generated migration code
# 4. Test in development
dotnet ef database update \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web

# 5. Generate SQL for production
dotnet ef migrations script 20250101000000_InitialCreate \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --output add-product-reviews.sql

# 6. Review SQL script
# 7. Test in staging
# 8. Apply to production
```

### Migration Best Practices

1. **Keep migrations small** - One logical change per migration
2. **Test thoroughly** - Test in dev and staging before production
3. **Use descriptive names** - `AddProductReviews` not `UpdateDb1`
4. **Review generated SQL** - Ensure it does what you expect
5. **Consider data migration** - Include data updates in migration if needed
6. **Document breaking changes** - Add comments explaining the change
7. **Use transactions** - Ensure atomicity of changes
8. **Plan for rollback** - Implement Down() method correctly
9. **Avoid manual edits** - Once applied, never modify existing migrations
10. **Version control** - Commit migrations with related code changes

## Troubleshooting

### Issue: EF Core tries to create existing tables

**Symptom:** Exception when starting application: "There is already an object named 'Product' in the database"

**Cause:** InitialCreate migration not registered in `__EFMigrationsHistory`

**Solution:**
```bash
sqlcmd -S your-server -d CYCLE_STORE -U user -P pass -i apply-initial-migration-existing-db.sql
```

### Issue: Property not found on entity

**Symptom:** Exception like "The property 'StandardCost' could not be found on entity type 'Product'"

**Cause:** Mismatch between entity configuration and domain model

**Solution:**
1. Check entity configuration in `ProductConfiguration.cs`
2. Ensure value object properties are correctly mapped with `OwnsOne`
3. Verify property names match between domain entity and configuration

### Issue: Migration already applied

**Symptom:** "Duplicate key in __EFMigrationsHistory"

**Cause:** Trying to register InitialCreate migration again

**Solution:** Check existing migrations:
```sql
SELECT * FROM [__EFMigrationsHistory];
```
No action needed if already present.

### Issue: Connection string not found

**Symptom:** "Connection string 'DefaultConnection' not found"

**Cause:** Missing or incorrect connection string in appsettings.json

**Solution:** Ensure `appsettings.json` contains:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CYCLE_STORE;Integrated Security=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
  }
}
```

## Benefits Realized

### Developer Experience
- ✅ Full IntelliSense support for entities
- ✅ Compile-time type checking
- ✅ Easier unit testing
- ✅ Better code organization
- ✅ Clear separation of concerns

### Team Collaboration
- ✅ All schema changes in version control
- ✅ Easy code reviews of database changes
- ✅ Automated migration in CI/CD
- ✅ Clear migration history
- ✅ Rollback capabilities

### Maintenance
- ✅ No more manual SQL scripts
- ✅ Database versioning
- ✅ Easy environment synchronization
- ✅ Migration testing before production
- ✅ Consistent schema across environments

### Business Logic
- ✅ Domain-driven design patterns
- ✅ Rich domain models with validation
- ✅ Business rules in code
- ✅ Domain events for integration
- ✅ Better encapsulation

## Conclusion

The migration from Database-First to Code-First is complete. The application now uses:
- Domain entities with business logic
- EF Core migrations for schema management
- Fluent API for database configuration
- Clean Architecture principles

All future database schema changes should be managed through EF Core migrations, providing version control, rollback capabilities, and improved developer experience.

## Additional Resources

- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Managing Migrations](https://docs.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [Fluent API Configuration](https://docs.microsoft.com/en-us/ef/core/modeling/)
- [Value Objects in DDD](https://docs.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/implement-value-objects)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
