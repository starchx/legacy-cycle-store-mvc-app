# CycleStore Database Migration and Deployment Guide

## Table of Contents
1. [Overview](#overview)
2. [Prerequisites](#prerequisites)
3. [Migration Strategy](#migration-strategy)
4. [Development Environment](#development-environment)
5. [Staging Environment](#staging-environment)
6. [Production Environment](#production-environment)
7. [Rollback Procedures](#rollback-procedures)
8. [Monitoring and Validation](#monitoring-and-validation)
9. [Troubleshooting](#troubleshooting)

---

## Overview

This document provides comprehensive step-by-step instructions for deploying database migrations to the CycleStore application across different environments. The migration strategy uses Entity Framework Core migrations with multiple deployment options for flexibility and safety.

### Migration Philosophy
- **Safety First:** All migrations should be tested in development and staging before production
- **Reversible:** Maintain rollback scripts for all migrations
- **Idempotent:** Use idempotent scripts that can be safely run multiple times
- **Auditable:** Log all migration activities for compliance and troubleshooting

---

## Prerequisites

### Required Tools

1. **.NET 8.0 SDK**
   ```bash
   # Verify installation
   dotnet --version
   ```

2. **EF Core Tools**
   ```bash
   # Install globally
   dotnet tool install --global dotnet-ef

   # Verify installation
   dotnet ef --version
   ```

3. **Database Access**
   - SQL Server Management Studio (SSMS) or Azure Data Studio
   - Appropriate database credentials
   - Network access to database server

4. **PowerShell or Bash**
   - Windows: PowerShell 5.1 or later
   - Linux/macOS: Bash 4.0 or later

### Required Permissions

- **Database:**
  - CREATE TABLE
  - ALTER TABLE
  - CREATE SCHEMA
  - CREATE INDEX
  - INSERT/UPDATE/DELETE data
  - VIEW DEFINITION

- **Server:**
  - Backup/restore permissions (recommended)
  - View server state (for monitoring)

---

## Migration Strategy

### Migration Types

The project supports three migration deployment methods:

| Method | Best For | Pros | Cons |
|--------|----------|------|------|
| **Automatic (Code)** | Development, CI/CD | Fast, automated, integrated | Less control, requires app restart |
| **Migration Bundle** | Production, Staging | Self-contained, no .NET needed | Pre-deployment step required |
| **SQL Scripts** | Production, Manual review | Full control, auditable | Manual process, more steps |

---

## Development Environment

### Automatic Migration on Startup

The application automatically applies migrations in development mode.

#### Configuration

**appsettings.Development.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CYCLE_STORE;Integrated Security=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
  },
  "Database": {
    "AutoMigrateOnStartup": true,
    "SeedData": true
  }
}
```

#### Process

1. **Start the Application**
   ```bash
   cd CycleStore.Web
   dotnet run
   ```

2. **Verify Migration**
   - Check console output for migration logs
   - Access health check endpoint: `http://localhost:5000/health`
   - Verify database schema in SSMS

#### Creating New Migrations

```bash
# Navigate to solution root
cd /path/to/legacy-cycle-store-mvc-app

# Create new migration
dotnet ef migrations add YourMigrationName \
    --project CycleStore.Infrastructure \
    --startup-project CycleStore.Web \
    --output-dir Data/Migrations

# Review generated migration
# Files created:
# - CycleStore.Infrastructure/Data/Migrations/{timestamp}_YourMigrationName.cs
# - CycleStore.Infrastructure/Data/Migrations/{timestamp}_YourMigrationName.Designer.cs
# - CycleStore.Infrastructure/Data/Migrations/CycleStoreDbContextModelSnapshot.cs

# Apply migration (development)
dotnet ef database update \
    --project CycleStore.Infrastructure \
    --startup-project CycleStore.Web
```

#### Removing Last Migration (if not applied)

```bash
dotnet ef migrations remove \
    --project CycleStore.Infrastructure \
    --startup-project CycleStore.Web
```

---

## Staging Environment

### Pre-Deployment Checklist

- [ ] Migration tested in development
- [ ] Database backup created
- [ ] Rollback script prepared
- [ ] Stakeholders notified
- [ ] Maintenance window scheduled (if needed)
- [ ] Health check endpoints verified

### Deployment Methods

#### Method 1: Using Migration Bundle

**Step 1: Generate Migration Bundle**

```bash
# Navigate to solution root
cd /path/to/legacy-cycle-store-mvc-app

# Run generation script
# Windows:
cd CycleStore.Infrastructure/Data/Migrations/Scripts
.\generate-migration-bundle.ps1 -Configuration Release -Output "./publish/efbundle"

# Linux/macOS:
cd CycleStore.Infrastructure/Data/Migrations/Scripts
./generate-migration-bundle.sh Release ./publish/efbundle
```

**Step 2: Copy Bundle to Staging Server**

```bash
# Using SCP (Linux/macOS)
scp publish/efbundle/efbundle user@staging-server:/opt/cyclestore/migrations/

# Using PowerShell (Windows)
Copy-Item -Path publish\efbundle\efbundle.exe -Destination \\staging-server\c$\deployments\cyclestore\migrations\
```

**Step 3: Create Backup**

```sql
-- Connect to staging database
BACKUP DATABASE [CYCLE_STORE]
TO DISK = '/var/backups/cyclestore/CYCLE_STORE_PreMigration_Staging_20250101.bak'
WITH FORMAT, COMPRESSION, STATS = 10;
```

**Step 4: Execute Migration Bundle**

```bash
# On staging server
cd /opt/cyclestore/migrations

# Dry run (check only)
./efbundle --connection "YourConnectionString" --verbose

# Apply migrations
./efbundle --connection "Server=staging-db;Database=CYCLE_STORE;User Id=app_user;Password=xxx;TrustServerCertificate=false;Encrypt=true;"
```

**Step 5: Verify Deployment**

```sql
-- Check applied migrations
SELECT * FROM [__EFMigrationsHistory] ORDER BY MigrationId DESC;

-- Verify schema
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'Production'
ORDER BY TABLE_NAME;
```

#### Method 2: Using SQL Scripts

**Step 1: Generate Idempotent SQL Scripts**

```bash
# Navigate to scripts directory
cd CycleStore.Infrastructure/Data/Migrations/Scripts

# Generate scripts
# Windows:
.\generate-idempotent-scripts.ps1 -Output "./staging-scripts"

# Linux/macOS:
./generate-idempotent-scripts.sh 0 "" ./staging-scripts
```

**Step 2: Review Generated Scripts**

```bash
# Files generated:
# - staging-scripts/migrations-idempotent.sql (safe to run multiple times)
# - staging-scripts/migrations-standard.sql (single run)
# - staging-scripts/README.md (usage instructions)
```

**Step 3: Create Backup**

```sql
BACKUP DATABASE [CYCLE_STORE]
TO DISK = '/var/backups/cyclestore/CYCLE_STORE_PreMigration_Staging.bak'
WITH FORMAT, COMPRESSION, STATS = 10;
```

**Step 4: Execute SQL Script**

Using **SQL Server Management Studio**:
1. Open `migrations-idempotent.sql`
2. Connect to staging database
3. Review the script
4. Execute the script
5. Verify success

Using **sqlcmd**:
```bash
sqlcmd -S staging-server -d CYCLE_STORE -U app_user -P password \
    -i staging-scripts/migrations-idempotent.sql \
    -o migration-output.log
```

Using **Azure CLI** (Azure SQL):
```bash
az sql db execute \
    --server staging-server \
    --name CYCLE_STORE \
    --username app_user \
    --password password \
    --file staging-scripts/migrations-idempotent.sql
```

**Step 5: Verify Deployment**

```bash
# Check health endpoints
curl https://staging.cyclestore.com/health
curl https://staging.cyclestore.com/health/ready

# Check application logs
tail -f /var/log/cyclestore/app.log
```

---

## Production Environment

### Pre-Deployment Checklist

- [ ] **Migration tested in staging** (MANDATORY)
- [ ] **Full database backup created** (MANDATORY)
- [ ] **Rollback script tested** (MANDATORY)
- [ ] **Change approval obtained**
- [ ] **Maintenance window scheduled**
- [ ] **Team members on standby**
- [ ] **Communication sent to stakeholders**
- [ ] **Monitoring alerts configured**
- [ ] **Performance baseline captured**

### Production Deployment Process

#### Phase 1: Pre-Deployment (30 minutes before)

**1. Notify Stakeholders**
```
Subject: CYCLE_STORE Database Migration - Starting in 30 minutes
Body: Database migration will begin at [TIME]. Expected duration: [X] minutes.
Expected downtime: [X] minutes (if any).
```

**2. Capture Performance Baseline**
```sql
-- Capture current statistics
SELECT
    database_name,
    COUNT(*) as table_count,
    SUM(row_count) as total_rows,
    SUM(used_space_kb) / 1024 as used_space_mb
FROM (
    SELECT
        DB_NAME() as database_name,
        s.name + '.' + t.name as table_name,
        SUM(p.rows) as row_count,
        SUM(a.used_pages) * 8 as used_space_kb
    FROM sys.tables t
    INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
    INNER JOIN sys.indexes i ON t.object_id = i.object_id
    INNER JOIN sys.partitions p ON i.object_id = p.object_id AND i.index_id = p.index_id
    INNER JOIN sys.allocation_units a ON p.partition_id = a.container_id
    WHERE s.name = 'Production'
    GROUP BY s.name, t.name
) AS subquery
GROUP BY database_name;
```

**3. Create Full Backup**
```sql
-- Production backup (MANDATORY)
BACKUP DATABASE [CYCLE_STORE]
TO DISK = '/var/backups/cyclestore/CYCLE_STORE_PreMigration_Production_20250101_020000.bak'
WITH
    FORMAT,
    COMPRESSION,
    COPY_ONLY,  -- Don't disrupt backup chain
    STATS = 10,
    NAME = 'CYCLE_STORE-Pre-Migration Production Backup',
    DESCRIPTION = 'Safety backup before migration deployment';

-- Verify backup
RESTORE VERIFYONLY
FROM DISK = '/var/backups/cyclestore/CYCLE_STORE_PreMigration_Production_20250101_020000.bak';
```

**4. Copy Backup Off-site**
```bash
# Copy to network storage
cp /var/backups/cyclestore/CYCLE_STORE_PreMigration_Production_20250101_020000.bak \
   /mnt/backup-nas/cyclestore/

# Or upload to cloud storage
az storage blob upload \
    --account-name cyclestorebackups \
    --container-name production-backups \
    --name CYCLE_STORE_PreMigration_Production_20250101_020000.bak \
    --file /var/backups/cyclestore/CYCLE_STORE_PreMigration_Production_20250101_020000.bak
```

#### Phase 2: Migration Deployment

**Option A: Zero-Downtime Deployment** (Recommended for compatible migrations)

```bash
# Step 1: Deploy migration bundle to separate deployment server
scp efbundle user@deployment-server:/opt/deployments/cyclestore/

# Step 2: Run migration (application stays running)
ssh user@deployment-server
cd /opt/deployments/cyclestore
./efbundle --connection "Server=prod-db;Database=CYCLE_STORE;User Id=migration_user;Password=xxx;Encrypt=true;"

# Step 3: Verify migration success
# Step 4: Deploy new application version
# Step 5: Restart application with graceful shutdown
```

**Option B: Maintenance Window Deployment** (For breaking changes)

```bash
# Step 1: Enable maintenance mode
curl -X POST https://api.cyclestore.com/admin/maintenance -d '{"enabled":true}'

# Step 2: Wait for in-flight requests to complete (30 seconds)
sleep 30

# Step 3: Stop application
ssh app-server-1 "systemctl stop cyclestore"
ssh app-server-2 "systemctl stop cyclestore"

# Step 4: Run migration
./efbundle --connection "Server=prod-db;Database=CYCLE_STORE;User Id=migration_user;Password=xxx;Encrypt=true;" --verbose

# Step 5: Verify migration
sqlcmd -S prod-db -d CYCLE_STORE -U app_user -Q "SELECT TOP 1 * FROM __EFMigrationsHistory ORDER BY MigrationId DESC"

# Step 6: Start application
ssh app-server-1 "systemctl start cyclestore"
ssh app-server-2 "systemctl start cyclestore"

# Step 7: Disable maintenance mode
curl -X POST https://api.cyclestore.com/admin/maintenance -d '{"enabled":false}'
```

#### Phase 3: Post-Deployment Validation

**1. Verify Migration Applied**
```sql
-- Check migration history
SELECT TOP 5 *
FROM [__EFMigrationsHistory]
ORDER BY MigrationId DESC;

-- Verify expected schema changes
-- (Add specific checks based on your migration)
```

**2. Health Checks**
```bash
# Basic health check
curl https://api.cyclestore.com/health

# Detailed health check
curl https://api.cyclestore.com/health -H "Accept: application/json" | jq .

# Database-specific health
curl https://api.cyclestore.com/health/ready
```

**3. Smoke Tests**
```bash
# Test critical endpoints
curl https://api.cyclestore.com/api/v1/products?pageSize=10
curl https://api.cyclestore.com/api/v1/categories
curl https://api.cyclestore.com/api/v1/products/1
```

**4. Monitor Application Logs**
```bash
# Check for errors
tail -f /var/log/cyclestore/app.log | grep -i error

# Check performance
tail -f /var/log/cyclestore/app.log | grep "SlowRequest"
```

**5. Database Performance Check**
```sql
-- Check for blocking queries
SELECT *
FROM sys.dm_exec_requests
WHERE blocking_session_id > 0;

-- Check query performance
SELECT TOP 10
    total_elapsed_time / execution_count as avg_elapsed_time_ms,
    execution_count,
    total_worker_time / execution_count as avg_cpu_time_ms,
    SUBSTRING(st.text, (qs.statement_start_offset/2) + 1,
        ((CASE qs.statement_end_offset
            WHEN -1 THEN DATALENGTH(st.text)
            ELSE qs.statement_end_offset
        END - qs.statement_start_offset)/2) + 1) AS statement_text
FROM sys.dm_exec_query_stats AS qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) AS st
ORDER BY total_elapsed_time DESC;
```

#### Phase 4: Communication

**Success Notification:**
```
Subject: CYCLE_STORE Database Migration - COMPLETED SUCCESSFULLY

The database migration for CYCLE_STORE has been completed successfully.

Start Time: [TIME]
End Time: [TIME]
Duration: [X] minutes
Downtime: [X] minutes

Applied Migrations:
- [Migration 1]
- [Migration 2]

Health Check Status: ✓ Healthy
Performance: ✓ Normal

The system is now fully operational.
```

---

## Rollback Procedures

### When to Rollback

Rollback if:
- Migration fails with errors
- Application cannot start after migration
- Data corruption detected
- Critical functionality broken
- Performance severely degraded

### Rollback Process

#### Quick Rollback (Restore from Backup)

**FASTEST METHOD - Recommended for critical issues**

```sql
-- Step 1: Disconnect all users
ALTER DATABASE [CYCLE_STORE] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

-- Step 2: Restore database from backup
RESTORE DATABASE [CYCLE_STORE]
FROM DISK = '/var/backups/cyclestore/CYCLE_STORE_PreMigration_Production_20250101_020000.bak'
WITH REPLACE, STATS = 10;

-- Step 3: Allow connections
ALTER DATABASE [CYCLE_STORE] SET MULTI_USER;

-- Step 4: Verify restoration
SELECT TOP 1 *
FROM [__EFMigrationsHistory]
ORDER BY MigrationId DESC;
```

**Estimated Time:** 5-15 minutes (depends on database size)

#### Manual Rollback (Using Rollback Script)

**USE ONLY IF:** Backup restore is not feasible

1. **Locate Rollback Script**
   ```bash
   cd CycleStore.Infrastructure/Data/Migrations/Scripts
   # Review rollback-migration.sql
   # Customize for your specific migration
   ```

2. **Execute Rollback Script**
   ```sql
   -- Follow instructions in rollback-migration.sql
   -- This is a TEMPLATE - must be customized
   ```

3. **Remove Migration from History**
   ```sql
   DELETE FROM [__EFMigrationsHistory]
   WHERE [MigrationId] = 'YourMigrationId';
   ```

#### Post-Rollback Steps

1. **Redeploy Previous Application Version**
   ```bash
   # Deploy previous version
   kubectl rollout undo deployment/cyclestore-api
   ```

2. **Verify Application Health**
   ```bash
   curl https://api.cyclestore.com/health
   ```

3. **Notify Stakeholders**
   ```
   Subject: CYCLE_STORE Database Migration - ROLLED BACK

   The database migration has been rolled back due to [REASON].
   System has been restored to previous state.
   Investigation and remediation plan will follow.
   ```

---

## Monitoring and Validation

### Real-Time Monitoring During Deployment

```bash
# Monitor CPU and Memory
top

# Monitor database connections
watch -n 5 'sqlcmd -S prod-db -Q "SELECT * FROM sys.dm_exec_sessions WHERE database_id = DB_ID(\"CYCLE_STORE\")"'

# Monitor application logs
tail -f /var/log/cyclestore/app.log

# Monitor health endpoints
watch -n 10 'curl -s https://api.cyclestore.com/health | jq'
```

### Post-Deployment Monitoring (First 24 Hours)

1. **Error Rates**: Monitor for increased error rates
2. **Response Times**: Check for performance degradation
3. **Database Queries**: Monitor slow queries
4. **Resource Usage**: CPU, Memory, Disk I/O
5. **Connection Pool**: Monitor connection pool exhaustion

### Key Metrics to Track

```sql
-- Database size growth
SELECT
    DB_NAME(database_id) AS DatabaseName,
    (SUM(size) * 8.0 / 1024) AS SizeMB
FROM sys.master_files
WHERE DB_NAME(database_id) = 'CYCLE_STORE'
GROUP BY database_id;

-- Table sizes
SELECT
    s.name AS SchemaName,
    t.name AS TableName,
    SUM(p.rows) AS RowCount,
    SUM(a.total_pages) * 8 / 1024 AS TotalSizeMB,
    SUM(a.used_pages) * 8 / 1024 AS UsedSizeMB
FROM sys.tables t
INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
INNER JOIN sys.indexes i ON t.object_id = i.object_id
INNER JOIN sys.partitions p ON i.object_id = p.object_id AND i.index_id = p.index_id
INNER JOIN sys.allocation_units a ON p.partition_id = a.container_id
WHERE s.name = 'Production'
GROUP BY s.name, t.name
ORDER BY TotalSizeMB DESC;
```

---

## Troubleshooting

### Common Issues and Solutions

#### Issue: Migration Bundle Fails with "Cannot Open Database"

**Cause:** Incorrect connection string or network issues

**Solution:**
```bash
# Test connectivity
sqlcmd -S server -U username -P password -d CYCLE_STORE -Q "SELECT 1"

# Check firewall rules
telnet server 1433

# Verify connection string format
```

#### Issue: "The migration '{migration}' has already been applied"

**Cause:** Using non-idempotent script or migration already applied

**Solution:**
Use the idempotent script instead:
```bash
./generate-idempotent-scripts.ps1
# Then run migrations-idempotent.sql
```

#### Issue: Timeout During Migration

**Cause:** Large data migration or long-running DDL operations

**Solution:**
```bash
# Increase command timeout
./efbundle --connection "...;CommandTimeout=600" --verbose

# Or split migration into smaller chunks
```

#### Issue: Application Cannot Connect After Migration

**Cause:** Schema changes not compatible with running application

**Solution:**
1. Stop application
2. Complete migration
3. Deploy compatible application version
4. Start application

#### Issue: Pending Migrations Warning in Health Check

**Cause:** Migration not applied or health check running before migration completes

**Solution:**
```bash
# Check migration status
dotnet ef migrations list --project CycleStore.Infrastructure --startup-project CycleStore.Web

# Apply pending migrations
dotnet ef database update --project CycleStore.Infrastructure --startup-project CycleStore.Web
```

---

## CI/CD Integration

### Azure DevOps Pipeline Example

```yaml
stages:
  - stage: DatabaseMigration
    jobs:
      - job: ApplyMigrations
        steps:
          - task: UseDotNet@2
            inputs:
              version: '8.0.x'

          - task: DotNetCoreCLI@2
            displayName: 'Install EF Core Tools'
            inputs:
              command: 'custom'
              custom: 'tool'
              arguments: 'install --global dotnet-ef'

          - task: PowerShell@2
            displayName: 'Create Database Backup'
            inputs:
              targetType: 'filePath'
              filePath: '$(System.DefaultWorkingDirectory)/scripts/backup-database.ps1'
              arguments: '-BackupType PreMigration'

          - task: PowerShell@2
            displayName: 'Generate Migration Bundle'
            inputs:
              targetType: 'filePath'
              filePath: '$(System.DefaultWorkingDirectory)/CycleStore.Infrastructure/Data/Migrations/Scripts/generate-migration-bundle.ps1'

          - task: Bash@3
            displayName: 'Apply Migrations'
            inputs:
              targetType: 'inline'
              script: |
                ./publish/efbundle/efbundle --connection "$(ConnectionString)" --verbose

          - task: PowerShell@2
            displayName: 'Verify Migration'
            inputs:
              targetType: 'inline'
              script: |
                Invoke-Sqlcmd -ServerInstance "$(SqlServer)" -Database "CYCLE_STORE" -Query "SELECT TOP 1 * FROM __EFMigrationsHistory ORDER BY MigrationId DESC"
```

### GitHub Actions Example

```yaml
name: Deploy Database Migrations

on:
  push:
    branches: [ main ]
  workflow_dispatch:

jobs:
  deploy-migrations:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0.x'

      - name: Install EF Core Tools
        run: dotnet tool install --global dotnet-ef

      - name: Generate Migration Bundle
        run: |
          cd CycleStore.Infrastructure/Data/Migrations/Scripts
          chmod +x generate-migration-bundle.sh
          ./generate-migration-bundle.sh Release ./publish/efbundle

      - name: Create Database Backup
        run: |
          sqlcmd -S ${{ secrets.SQL_SERVER }} -U ${{ secrets.SQL_USER }} -P ${{ secrets.SQL_PASSWORD }} \
            -Q "BACKUP DATABASE [CYCLE_STORE] TO DISK = '/var/backups/cyclestore/pre-migration.bak' WITH FORMAT, COMPRESSION"

      - name: Apply Migrations
        run: |
          ./publish/efbundle/efbundle --connection "${{ secrets.CONNECTION_STRING }}" --verbose

      - name: Health Check
        run: |
          curl -f https://api.cyclestore.com/health || exit 1
```

---

## Best Practices Summary

### DO
✓ Always create backups before migrations
✓ Test migrations in staging first
✓ Use idempotent scripts for production
✓ Monitor closely during and after deployment
✓ Keep rollback scripts ready
✓ Document every deployment
✓ Communicate with stakeholders
✓ Use connection retry policies
✓ Validate health checks post-deployment

### DON'T
✗ Deploy to production without staging test
✗ Skip backups (EVER!)
✗ Deploy during peak hours (without good reason)
✗ Ignore warning signs during deployment
✗ Deploy complex migrations without maintenance window
✗ Delete old migrations from version control
✗ Modify applied migrations
✗ Use non-idempotent scripts in production

---

## Additional Resources

- **Database Schema Documentation:** `CycleStore.Infrastructure/Data/Migrations/DATABASE_SCHEMA.md`
- **Backup Strategy:** `CycleStore.Infrastructure/Data/Migrations/Scripts/database-backup-strategy.md`
- **Rollback Template:** `CycleStore.Infrastructure/Data/Migrations/Scripts/rollback-migration.sql`
- **EF Core Migrations:** https://docs.microsoft.com/ef/core/managing-schemas/migrations/
- **SQL Server Best Practices:** https://docs.microsoft.com/sql/relational-databases/

---

**Document Version:** 1.0
**Last Updated:** 2025-01-01
**Next Review:** 2025-04-01
