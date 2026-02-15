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

## Additional Resources

### Documentation
- **[DATABASE_SCHEMA.md](DATABASE_SCHEMA.md)** - Comprehensive database schema documentation including tables, relationships, indexes, and data types
- **[DEPLOYMENT.md](../../../../DEPLOYMENT.md)** - Complete deployment guide with step-by-step instructions for all environments
- **[database-backup-strategy.md](Scripts/database-backup-strategy.md)** - Database backup and disaster recovery procedures

### Scripts Directory (`Scripts/`)

#### Deployment Scripts
- **`deploy-production.ps1` / `deploy-production.sh`** - Automated production deployment with safety checks and rollback capability
- **`generate-migration-bundle.ps1` / `generate-migration-bundle.sh`** - Generate self-contained migration bundles for production
- **`generate-idempotent-scripts.ps1` / `generate-idempotent-scripts.sh`** - Generate idempotent SQL scripts for manual deployment

#### Maintenance Scripts
- **`rollback-migration.sql`** - Template for creating rollback scripts for disaster recovery
- **`apply-initial-migration-existing-db.sql`** - Script to register initial migration on existing databases
- **`verify-schema.sql`** - Script to verify database schema integrity

### Usage Examples

#### Generate Migration Bundle for Production
```powershell
# Windows
cd CycleStore.Infrastructure/Data/Migrations/Scripts
.\generate-migration-bundle.ps1 -Configuration Release -Output "./publish/efbundle"

# Linux/macOS
cd CycleStore.Infrastructure/Data/Migrations/Scripts
./generate-migration-bundle.sh Release ./publish/efbundle
```

#### Generate Idempotent SQL Scripts
```powershell
# Windows
.\generate-idempotent-scripts.ps1 -Output "./sql-scripts"

# Linux/macOS
./generate-idempotent-scripts.sh 0 "" ./sql-scripts
```

#### Deploy to Production with Full Safety Checks
```powershell
# Windows
.\deploy-production.ps1 -ConnectionString "Server=prod-server;Database=CYCLE_STORE;..."

# Linux/macOS
./deploy-production.sh --connection "Server=prod-server;Database=CYCLE_STORE;..."
```

### Database Health Checks

The application includes comprehensive health checks for database monitoring:

- **`/health`** - Overall application health including database connectivity
- **`/health/ready`** - Readiness check including database schema version verification
- **`/health/database-detailed`** - Detailed database health with migration status
- **`/health/database-schema-version`** - Schema version and pending migrations check

Health check endpoints return:
- Database connectivity status
- Applied migrations count
- Pending migrations count (with warnings if any exist)
- Latest migration ID
- Schema version

### Connection Resilience

The application is configured with automatic retry policies for transient database failures:

**Configuration** (`appsettings.json`):
```json
{
  "Database": {
    "MaxRetryCount": 3,
    "MaxRetryDelay": 30,
    "CommandTimeout": 30,
    "EnableSensitiveDataLogging": false,
    "EnableDetailedErrors": false
  }
}
```

**Features:**
- Automatic retry on transient failures (connection timeouts, deadlocks, etc.)
- Exponential backoff between retries
- Configurable retry count and delay
- Connection pooling for optimal performance

## Migration Deployment Strategies

### Strategy 1: Automatic (Development)
- **When:** Development environment only
- **How:** Migrations applied automatically on application startup
- **Pros:** Fast, convenient for rapid development
- **Cons:** No manual review, less control

### Strategy 2: Migration Bundle (Staging/Production)
- **When:** Staging and production deployments
- **How:** Self-contained executable applies migrations
- **Pros:** No .NET runtime needed on database server, fast deployment
- **Cons:** Requires pre-deployment step to generate bundle

### Strategy 3: SQL Scripts (Production)
- **When:** Production deployments requiring manual review
- **How:** Generate and review SQL scripts before execution
- **Pros:** Full control, auditable, can be reviewed by DBAs
- **Cons:** More manual steps, requires SQL tools

**Recommendation:** Use Strategy 3 (SQL Scripts) for production deployments to maintain full control and enable thorough review.

## Emergency Procedures

### Rollback After Failed Migration

1. **Stop the application** to prevent further database access
2. **Assess database state** - Check migration history and schema integrity
3. **Restore from backup** (fastest method):
   ```sql
   ALTER DATABASE [CYCLE_STORE] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
   RESTORE DATABASE [CYCLE_STORE] FROM DISK = 'backup-file.bak' WITH REPLACE;
   ALTER DATABASE [CYCLE_STORE] SET MULTI_USER;
   ```
4. **Redeploy previous application version**
5. **Notify stakeholders** and document the incident

### Contact Information

- **Database Administrator:** [Your DBA contact]
- **DevOps Team:** [Your DevOps contact]
- **Emergency Hotline:** [Your emergency contact]

## Compliance and Auditing

All database migrations should be:
- **Reviewed** by at least one team member before production
- **Tested** in staging environment
- **Documented** with clear descriptions and purposes
- **Logged** in the deployment tracking system
- **Backed up** before and after deployment

Maintain audit trail including:
- Migration timestamp
- Applied by (user/system)
- Environment (dev/staging/production)
- Success/failure status
- Any issues encountered
- Rollback actions taken (if applicable)
