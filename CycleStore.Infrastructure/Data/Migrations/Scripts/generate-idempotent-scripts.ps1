# =============================================
# Script: Generate Idempotent SQL Migration Scripts
# Purpose: Create SQL scripts that can be safely run multiple times
# Usage: .\generate-idempotent-scripts.ps1 [-From "0"] [-To "Latest"] [-Output "./sql-scripts"]
# =============================================

param(
    [string]$From = "0",
    [string]$To = "",
    [string]$Output = "./sql-scripts",
    [string]$ProjectPath = "../../..",
    [string]$StartupProject = "CycleStore.Web",
    [string]$InfrastructureProject = "CycleStore.Infrastructure"
)

$ErrorActionPreference = "Stop"

Write-Host "======================================" -ForegroundColor Cyan
Write-Host "Idempotent SQL Script Generator" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""

# Navigate to the solution root
$solutionRoot = Resolve-Path "$PSScriptRoot/$ProjectPath"
Write-Host "Solution Root: $solutionRoot" -ForegroundColor Yellow
Set-Location $solutionRoot

# Check if dotnet CLI and EF Core tools are available
Write-Host ""
Write-Host "Checking .NET SDK and EF Core Tools..." -ForegroundColor Green
try {
    $dotnetVersion = dotnet --version
    Write-Host "✓ .NET SDK Version: $dotnetVersion" -ForegroundColor Green

    $efVersion = dotnet ef --version
    Write-Host "✓ EF Core Tools Version: $efVersion" -ForegroundColor Green
}
catch {
    Write-Host "✗ ERROR: .NET SDK or EF Core Tools not found" -ForegroundColor Red
    exit 1
}

# Create output directory
$outputPath = Join-Path $solutionRoot $Output
if (-not (Test-Path $outputPath)) {
    New-Item -ItemType Directory -Path $outputPath -Force | Out-Null
    Write-Host "✓ Created output directory: $outputPath" -ForegroundColor Green
}

Write-Host ""
Write-Host "Generating idempotent SQL scripts..." -ForegroundColor Green
Write-Host "  From Migration: $From" -ForegroundColor Yellow
Write-Host "  To Migration: $(if ($To) { $To } else { 'Latest' })" -ForegroundColor Yellow

# Build the command
$scriptCommand = "dotnet ef migrations script " +
    "--project $InfrastructureProject " +
    "--startup-project $StartupProject " +
    "--idempotent " +
    "--output `"$outputPath/migrations-idempotent.sql`""

if ($From -ne "0") {
    $scriptCommand += " --from $From"
}

if ($To) {
    $scriptCommand += " --to $To"
}

# Execute the command
Write-Host ""
Write-Host "Executing: $scriptCommand" -ForegroundColor Gray
Invoke-Expression $scriptCommand

if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ ERROR: Failed to generate SQL scripts" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "✓ Idempotent SQL script generated successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "Script Location: $outputPath/migrations-idempotent.sql" -ForegroundColor Cyan

# Generate non-idempotent script as well for comparison
Write-Host ""
Write-Host "Generating standard SQL script (non-idempotent)..." -ForegroundColor Green

$standardScriptCommand = "dotnet ef migrations script " +
    "--project $InfrastructureProject " +
    "--startup-project $StartupProject " +
    "--output `"$outputPath/migrations-standard.sql`""

if ($From -ne "0") {
    $standardScriptCommand += " --from $From"
}

if ($To) {
    $standardScriptCommand += " --to $To"
}

Invoke-Expression $standardScriptCommand

if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Standard SQL script generated successfully!" -ForegroundColor Green
    Write-Host "Script Location: $outputPath/migrations-standard.sql" -ForegroundColor Cyan
}

# List all available migrations
Write-Host ""
Write-Host "Available Migrations:" -ForegroundColor Yellow
dotnet ef migrations list --project $InfrastructureProject --startup-project $StartupProject

# Create a README file in the output directory
$readmePath = Join-Path $outputPath "README.md"
$readmeContent = @"
# SQL Migration Scripts

This directory contains SQL migration scripts generated from Entity Framework Core migrations.

## Files

### migrations-idempotent.sql
- **Type:** Idempotent script (safe to run multiple times)
- **Purpose:** Can be executed on any database, will only apply pending migrations
- **Usage:** Recommended for automated deployments and production environments
- **Safety:** Contains checks to prevent re-applying migrations

### migrations-standard.sql
- **Type:** Standard script (single execution)
- **Purpose:** Contains raw SQL without idempotency checks
- **Usage:** For manual review and understanding migration changes
- **Safety:** Should only be run once on a clean database

## Usage Instructions

### Manual Deployment (SQL Server Management Studio or Azure Data Studio)
1. Connect to your target database
2. Open the ``migrations-idempotent.sql`` file
3. Review the script contents
4. Execute the script
5. Verify the results

### Automated Deployment (CI/CD Pipeline)
``````powershell
# Using sqlcmd (Windows)
sqlcmd -S your-server -d CYCLE_STORE -U your-username -P your-password -i migrations-idempotent.sql

# Using Azure CLI
az sql db execute -s your-server -n CYCLE_STORE -u your-username -p your-password --file migrations-idempotent.sql
``````

### Validation
After applying migrations, verify the deployment:
``````sql
-- Check applied migrations
SELECT * FROM [__EFMigrationsHistory] ORDER BY MigrationId;

-- Verify table structure
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'Production'
ORDER BY TABLE_NAME;
``````

## Best Practices

1. **Always backup before applying migrations**
2. **Test scripts in a staging environment first**
3. **Review the SQL before executing in production**
4. **Use idempotent scripts for production deployments**
5. **Keep a copy of the script with your deployment documentation**

## Troubleshooting

### Script fails with "Object already exists"
- You may be using the standard script on a database that already has some migrations applied
- Solution: Use the idempotent script instead, or generate a script from a specific migration forward

### Script timeout
- Large data migrations may take significant time
- Solution: Increase the command timeout in your SQL client

### Permission errors
- The database user needs appropriate permissions to create/alter schema objects
- Required permissions: CREATE TABLE, ALTER TABLE, CREATE SCHEMA, CREATE INDEX

## Regenerating Scripts

To regenerate these scripts:
``````powershell
# Generate all migrations
.\generate-idempotent-scripts.ps1

# Generate from a specific migration
.\generate-idempotent-scripts.ps1 -From "20250101000000_InitialCreate"

# Generate up to a specific migration
.\generate-idempotent-scripts.ps1 -To "20250102000000_NextMigration"
``````

---
**Generated:** $(Get-Date -Format "yyyy-MM-dd HH:mm:ss")
**EF Core Migration Tool Version:** $(dotnet ef --version)
"@

Set-Content -Path $readmePath -Value $readmeContent
Write-Host ""
Write-Host "✓ README.md created in output directory" -ForegroundColor Green

Write-Host ""
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "Script Generation Complete!" -ForegroundColor Green
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "1. Review the generated SQL scripts" -ForegroundColor White
Write-Host "2. Test in a staging environment" -ForegroundColor White
Write-Host "3. Backup your production database" -ForegroundColor White
Write-Host "4. Apply migrations using the idempotent script" -ForegroundColor White
Write-Host ""
