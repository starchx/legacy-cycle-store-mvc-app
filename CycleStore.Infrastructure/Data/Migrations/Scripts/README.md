# Database Migration Scripts

This directory contains SQL scripts for managing database migrations in different scenarios.

## Scripts Overview

### 1. verify-schema.sql
**Purpose:** Verify that the existing database schema matches the expected structure before registering the initial migration.

**When to use:**
- Before applying the initial migration to an existing database
- To validate that the database structure is correct
- When troubleshooting schema issues

**How to run:**
```bash
sqlcmd -S localhost -d CYCLE_STORE -E -i verify-schema.sql
```

**Expected output:**
- Should show ✓ marks for all required tables and columns
- Any ✗ marks indicate missing or incorrect schema elements

### 2. apply-initial-migration-existing-db.sql
**Purpose:** Register the InitialCreate migration without executing it, for existing databases that already have the correct schema.

**When to use:**
- After migrating from Database-First (EDMX) to Code-First
- When the database schema already exists and matches the migration
- For production databases transitioning to Code-First

**How to run:**
```bash
sqlcmd -S localhost -d CYCLE_STORE -E -i apply-initial-migration-existing-db.sql
```

**What it does:**
1. Creates the `__EFMigrationsHistory` table if it doesn't exist
2. Inserts a record for the InitialCreate migration
3. Does NOT execute the migration (doesn't create/alter tables)
4. Allows future migrations to be applied normally

**IMPORTANT:** Only run this script if:
- The database schema already exists
- You have verified the schema using `verify-schema.sql`
- You are transitioning from Database-First to Code-First

## Workflow for Existing Production Database

Follow these steps to transition an existing production database to Code-First migrations:

### Step 1: Backup the Database
```sql
BACKUP DATABASE [CYCLE_STORE]
TO DISK = 'C:\Backups\CYCLE_STORE_PreMigration.bak'
WITH FORMAT, INIT, NAME = 'Pre-Migration Full Backup';
```

### Step 2: Verify Schema
```bash
sqlcmd -S your-server -d CYCLE_STORE -U your-user -P your-password -i verify-schema.sql
```

Review the output carefully. All required tables and columns should exist.

### Step 3: Register Initial Migration
```bash
sqlcmd -S your-server -d CYCLE_STORE -U your-user -P your-password -i apply-initial-migration-existing-db.sql
```

### Step 4: Verify Migration Registration
```sql
SELECT [MigrationId], [ProductVersion]
FROM [__EFMigrationsHistory]
ORDER BY [MigrationId];
```

You should see one row:
```
MigrationId                    | ProductVersion
------------------------------ | --------------
20250101000000_InitialCreate   | 8.0.0
```

### Step 5: Test Application
1. Start the application
2. Verify that it connects to the database
3. Verify that data access works correctly
4. Check logs for any EF Core errors

### Step 6: Apply Future Migrations
Once the initial migration is registered, future schema changes can be managed through normal EF Core migrations:

```bash
# Generate migration
dotnet ef migrations add AddNewFeature \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web

# Generate SQL script for production
dotnet ef migrations script 20250101000000_InitialCreate \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --output add-new-feature.sql

# Review and apply the script
sqlcmd -S your-server -d CYCLE_STORE -U your-user -P your-password -i add-new-feature.sql
```

## Workflow for New Database

For a completely new database (development, testing, or new environments):

### Option 1: Using EF Core Tools
```bash
# Create database and apply all migrations
dotnet ef database update \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web
```

### Option 2: Using SQL Scripts
```bash
# Generate SQL for all migrations
dotnet ef migrations script \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --output create-database.sql

# Apply the script
sqlcmd -S localhost -d CYCLE_STORE -E -i create-database.sql
```

## Troubleshooting

### Issue: "Cannot insert duplicate key in object 'dbo.__EFMigrationsHistory'"
**Cause:** The InitialCreate migration is already registered.

**Solution:** Check existing migrations:
```sql
SELECT * FROM [__EFMigrationsHistory];
```

If the migration already exists, no action is needed.

### Issue: "Invalid object name 'Production.Product'"
**Cause:** The database schema doesn't exist.

**Solution:**
1. Verify you're connected to the correct database
2. Run `verify-schema.sql` to check the schema
3. If tables don't exist, you need to create them first or use a database backup

### Issue: "Must declare the scalar variable @MigrationId"
**Cause:** Incorrect parameter syntax in custom script.

**Solution:** Ensure the script uses proper T-SQL syntax. The provided scripts use literal strings with the `N` prefix for nvarchar.

### Issue: EF Core tries to create existing tables
**Cause:** The InitialCreate migration is not registered in `__EFMigrationsHistory`.

**Solution:** Run `apply-initial-migration-existing-db.sql` to register the migration without executing it.

## Best Practices

1. **Always backup before making changes** - Database changes can be destructive
2. **Test in non-production first** - Verify scripts work in dev/staging before production
3. **Use transactions** - Wrap destructive operations in transactions for easy rollback
4. **Review generated SQL** - Always review migration scripts before applying to production
5. **Document changes** - Keep notes about when and why migrations were applied
6. **Use source control** - Commit all migration files and scripts to version control
7. **Monitor after deployment** - Watch logs and metrics after applying migrations

## CI/CD Integration

For automated deployments, use idempotent scripts:

```bash
# Generate idempotent migration script
dotnet ef migrations script --idempotent \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --output $(Build.ArtifactStagingDirectory)/migration.sql
```

Idempotent scripts can be safely run multiple times without causing errors.

## Connection String Examples

### Windows Authentication
```bash
sqlcmd -S localhost -d CYCLE_STORE -E -i script.sql
```

### SQL Server Authentication
```bash
sqlcmd -S localhost -d CYCLE_STORE -U sa -P YourPassword -i script.sql
```

### Azure SQL Database
```bash
sqlcmd -S your-server.database.windows.net -d CYCLE_STORE -U your-user -P your-password -i script.sql
```

## Additional Resources

- [EF Core Migrations Overview](https://docs.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [SQL Server Backup and Restore](https://docs.microsoft.com/en-us/sql/relational-databases/backup-restore/)
- [sqlcmd Utility](https://docs.microsoft.com/en-us/sql/tools/sqlcmd-utility)
