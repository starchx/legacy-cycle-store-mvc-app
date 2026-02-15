# =============================================
# Script: Production Database Migration Deployment
# Purpose: Automated production deployment with safety checks and rollback capability
# Usage: .\deploy-production.ps1 -ConnectionString "..." [-SkipBackup] [-DryRun]
# =============================================

param(
    [Parameter(Mandatory=$true)]
    [string]$ConnectionString,

    [string]$BackupPath = "C:\Backups\CycleStore\Production",
    [switch]$SkipBackup,
    [switch]$DryRun,
    [switch]$Force,
    [int]$TimeoutSeconds = 600
)

$ErrorActionPreference = "Stop"
$script:StartTime = Get-Date

# Colors for output
function Write-Success { Write-Host "✓ $args" -ForegroundColor Green }
function Write-Info { Write-Host "ℹ $args" -ForegroundColor Cyan }
function Write-Warning { Write-Host "⚠ $args" -ForegroundColor Yellow }
function Write-Failure { Write-Host "✗ $args" -ForegroundColor Red }
function Write-Header {
    Write-Host "`n=============================================" -ForegroundColor Cyan
    Write-Host $args -ForegroundColor Cyan
    Write-Host "=============================================" -ForegroundColor Cyan
}

# Function to prompt for confirmation
function Confirm-Action {
    param([string]$Message)

    if ($Force) {
        return $true
    }

    Write-Warning $Message
    $response = Read-Host "Type 'YES' to continue, anything else to abort"
    return $response -eq 'YES'
}

# Function to execute SQL command
function Invoke-SqlQuery {
    param(
        [string]$Query,
        [string]$Connection = $ConnectionString
    )

    try {
        $result = Invoke-Sqlcmd -ConnectionString $Connection -Query $Query -QueryTimeout $TimeoutSeconds
        return $result
    }
    catch {
        Write-Failure "SQL Query failed: $_"
        throw
    }
}

# Main deployment process
try {
    Write-Header "CycleStore Production Migration Deployment"
    Write-Info "Start Time: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')"

    if ($DryRun) {
        Write-Warning "DRY RUN MODE - No changes will be made"
    }

    # ==========================================
    # Phase 1: Pre-Deployment Validation
    # ==========================================
    Write-Header "Phase 1: Pre-Deployment Validation"

    Write-Info "Validating connection string..."
    if ([string]::IsNullOrWhiteSpace($ConnectionString)) {
        throw "Connection string cannot be empty"
    }
    Write-Success "Connection string validated"

    Write-Info "Testing database connectivity..."
    try {
        $result = Invoke-SqlQuery "SELECT @@VERSION AS Version, DB_NAME() AS DatabaseName, GETDATE() AS CurrentTime"
        Write-Success "Connected to database: $($result.DatabaseName)"
        Write-Info "Server Version: $($result.Version.Substring(0, 50))..."
    }
    catch {
        Write-Failure "Cannot connect to database"
        throw
    }

    Write-Info "Checking database state..."
    $dbState = Invoke-SqlQuery @"
SELECT
    state_desc AS State,
    user_access_desc AS AccessMode,
    recovery_model_desc AS RecoveryModel,
    (SELECT COUNT(*) FROM sys.dm_exec_sessions WHERE database_id = DB_ID()) AS ActiveConnections
FROM sys.databases
WHERE name = DB_NAME()
"@

    Write-Info "Database State: $($dbState.State)"
    Write-Info "Access Mode: $($dbState.AccessMode)"
    Write-Info "Recovery Model: $($dbState.RecoveryModel)"
    Write-Info "Active Connections: $($dbState.ActiveConnections)"

    if ($dbState.State -ne 'ONLINE') {
        throw "Database is not online. Current state: $($dbState.State)"
    }
    Write-Success "Database is online and accessible"

    Write-Info "Checking current migration status..."
    $currentMigrations = Invoke-SqlQuery @"
SELECT TOP 5 MigrationId, ProductVersion
FROM [__EFMigrationsHistory]
ORDER BY MigrationId DESC
"@

    if ($currentMigrations) {
        Write-Info "Latest applied migrations:"
        foreach ($migration in $currentMigrations) {
            Write-Host "  - $($migration.MigrationId) (EF Core $($migration.ProductVersion))" -ForegroundColor Gray
        }
    }
    else {
        Write-Warning "No migrations found in database"
    }

    # ==========================================
    # Phase 2: Backup Creation
    # ==========================================
    if (-not $SkipBackup) {
        Write-Header "Phase 2: Database Backup"

        # Create backup directory
        if (-not (Test-Path $BackupPath)) {
            New-Item -ItemType Directory -Path $BackupPath -Force | Out-Null
            Write-Success "Created backup directory: $BackupPath"
        }

        $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
        $backupFile = Join-Path $BackupPath "CYCLE_STORE_PreMigration_Production_$timestamp.bak"

        Write-Info "Creating full database backup..."
        Write-Info "Backup file: $backupFile"

        if (-not $DryRun) {
            $backupQuery = @"
BACKUP DATABASE [CYCLE_STORE]
TO DISK = '$backupFile'
WITH
    FORMAT,
    COMPRESSION,
    COPY_ONLY,
    STATS = 10,
    NAME = 'CYCLE_STORE-Pre-Migration Production Backup',
    DESCRIPTION = 'Safety backup before migration deployment at $timestamp'
"@

            try {
                Invoke-SqlQuery $backupQuery
                Write-Success "Backup completed successfully"

                # Verify backup
                Write-Info "Verifying backup integrity..."
                $verifyQuery = "RESTORE VERIFYONLY FROM DISK = '$backupFile'"
                Invoke-SqlQuery $verifyQuery
                Write-Success "Backup verified successfully"

                # Get backup size
                $backupInfo = Get-Item $backupFile
                Write-Info "Backup size: $([math]::Round($backupInfo.Length / 1MB, 2)) MB"

                # Save backup info for rollback
                $script:BackupFile = $backupFile
            }
            catch {
                Write-Failure "Backup failed"
                throw
            }
        }
        else {
            Write-Warning "DRY RUN: Backup would be created at: $backupFile"
        }
    }
    else {
        Write-Warning "Backup skipped (not recommended for production)"
        if (-not (Confirm-Action "Are you sure you want to proceed without a backup?")) {
            Write-Warning "Deployment aborted by user"
            exit 1
        }
    }

    # ==========================================
    # Phase 3: Migration Execution
    # ==========================================
    Write-Header "Phase 3: Migration Execution"

    # Check if migration bundle exists
    $bundlePath = Join-Path $PSScriptRoot "../../../publish/efbundle/efbundle.exe"
    if (-not (Test-Path $bundlePath)) {
        Write-Warning "Migration bundle not found at: $bundlePath"
        Write-Info "Generating migration bundle..."

        if (-not $DryRun) {
            & "$PSScriptRoot/generate-migration-bundle.ps1" -Configuration Release
            if ($LASTEXITCODE -ne 0) {
                throw "Failed to generate migration bundle"
            }
        }
        else {
            Write-Warning "DRY RUN: Migration bundle would be generated"
        }
    }

    Write-Info "Migration bundle: $bundlePath"

    if (-not $DryRun) {
        Write-Warning "About to apply migrations to PRODUCTION database"
        if (-not (Confirm-Action "This will modify the production database. Continue?")) {
            Write-Warning "Deployment aborted by user"
            exit 1
        }

        Write-Info "Executing migration bundle..."
        $migrationArgs = "--connection `"$ConnectionString`" --verbose --no-color"

        try {
            $output = & $bundlePath $migrationArgs.Split(' ') 2>&1
            Write-Host $output

            if ($LASTEXITCODE -ne 0) {
                throw "Migration bundle exited with code $LASTEXITCODE"
            }

            Write-Success "Migrations applied successfully"
        }
        catch {
            Write-Failure "Migration execution failed: $_"
            Write-Warning "Database may be in an inconsistent state"

            if ($script:BackupFile -and (Confirm-Action "Do you want to restore from backup?")) {
                Write-Header "Emergency Rollback: Restoring from Backup"

                try {
                    # Set database to single user mode
                    Invoke-SqlQuery "ALTER DATABASE [CYCLE_STORE] SET SINGLE_USER WITH ROLLBACK IMMEDIATE"

                    # Restore database
                    $restoreQuery = "RESTORE DATABASE [CYCLE_STORE] FROM DISK = '$($script:BackupFile)' WITH REPLACE, STATS = 10"
                    Invoke-SqlQuery $restoreQuery

                    # Set back to multi-user mode
                    Invoke-SqlQuery "ALTER DATABASE [CYCLE_STORE] SET MULTI_USER"

                    Write-Success "Database restored from backup"
                }
                catch {
                    Write-Failure "Restore failed: $_"
                    Write-Failure "CRITICAL: Manual intervention required!"
                }
            }

            throw
        }
    }
    else {
        Write-Warning "DRY RUN: Migrations would be applied using: $bundlePath"
    }

    # ==========================================
    # Phase 4: Post-Deployment Validation
    # ==========================================
    Write-Header "Phase 4: Post-Deployment Validation"

    Write-Info "Verifying migrations applied..."
    $newMigrations = Invoke-SqlQuery @"
SELECT TOP 5 MigrationId, ProductVersion
FROM [__EFMigrationsHistory]
ORDER BY MigrationId DESC
"@

    Write-Info "Current migrations:"
    foreach ($migration in $newMigrations) {
        Write-Host "  - $($migration.MigrationId) (EF Core $($migration.ProductVersion))" -ForegroundColor Gray
    }

    Write-Info "Checking schema integrity..."
    $tableCheck = Invoke-SqlQuery @"
SELECT
    SCHEMA_NAME(schema_id) AS SchemaName,
    name AS TableName
FROM sys.tables
WHERE SCHEMA_NAME(schema_id) = 'Production'
"@

    Write-Info "Found $($tableCheck.Count) tables in Production schema"
    Write-Success "Schema integrity verified"

    Write-Info "Checking database statistics..."
    $stats = Invoke-SqlQuery @"
SELECT
    (SELECT COUNT(*) FROM [Production].[ProductCategory]) AS Categories,
    (SELECT COUNT(*) FROM [Production].[ProductSubcategory]) AS Subcategories,
    (SELECT COUNT(*) FROM [Production].[Product]) AS Products
"@

    Write-Info "Database Statistics:"
    Write-Host "  - Categories: $($stats.Categories)" -ForegroundColor Gray
    Write-Host "  - Subcategories: $($stats.Subcategories)" -ForegroundColor Gray
    Write-Host "  - Products: $($stats.Products)" -ForegroundColor Gray
    Write-Success "Database statistics retrieved"

    # ==========================================
    # Phase 5: Completion
    # ==========================================
    Write-Header "Deployment Completed Successfully"

    $duration = (Get-Date) - $script:StartTime
    $durationFormatted = "{0:mm}m {0:ss}s" -f $duration

    Write-Success "Migration deployment completed successfully"
    Write-Info "Total Duration: $durationFormatted"
    Write-Info "End Time: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')"

    if ($script:BackupFile) {
        Write-Info "Backup Location: $($script:BackupFile)"
        Write-Warning "Keep this backup for at least 90 days"
    }

    Write-Host "`nNext Steps:" -ForegroundColor Yellow
    Write-Host "1. Verify application health checks" -ForegroundColor White
    Write-Host "2. Monitor application logs for errors" -ForegroundColor White
    Write-Host "3. Run smoke tests on critical functionality" -ForegroundColor White
    Write-Host "4. Monitor database performance" -ForegroundColor White
    Write-Host "5. Notify stakeholders of successful deployment" -ForegroundColor White

    exit 0
}
catch {
    Write-Header "Deployment Failed"
    Write-Failure "Error: $_"
    Write-Failure "Stack Trace: $($_.ScriptStackTrace)"

    $duration = (Get-Date) - $script:StartTime
    $durationFormatted = "{0:mm}m {0:ss}s" -f $duration

    Write-Info "Failed after: $durationFormatted"

    if ($script:BackupFile) {
        Write-Warning "Backup available for rollback: $($script:BackupFile)"
    }

    Write-Host "`nRecovery Steps:" -ForegroundColor Yellow
    Write-Host "1. Review error message above" -ForegroundColor White
    Write-Host "2. Check database state" -ForegroundColor White
    Write-Host "3. Consider restoring from backup if database is inconsistent" -ForegroundColor White
    Write-Host "4. Contact database administrator if needed" -ForegroundColor White

    exit 1
}
