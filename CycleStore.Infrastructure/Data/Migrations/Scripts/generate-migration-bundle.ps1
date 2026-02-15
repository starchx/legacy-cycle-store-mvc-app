# =============================================
# Script: Generate EF Core Migration Bundle
# Purpose: Create a self-contained executable for applying migrations in production
# Usage: .\generate-migration-bundle.ps1 [-Configuration Release] [-Output "./publish/efbundle"]
# =============================================

param(
    [string]$Configuration = "Release",
    [string]$Output = "./publish/efbundle",
    [string]$ProjectPath = "../../..",
    [string]$StartupProject = "CycleStore.Web",
    [string]$InfrastructureProject = "CycleStore.Infrastructure"
)

$ErrorActionPreference = "Stop"

Write-Host "======================================" -ForegroundColor Cyan
Write-Host "EF Core Migration Bundle Generator" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""

# Validate that we're in the correct directory
$currentDir = Get-Location
Write-Host "Current Directory: $currentDir" -ForegroundColor Yellow

# Navigate to the solution root
$solutionRoot = Resolve-Path "$PSScriptRoot/$ProjectPath"
Write-Host "Solution Root: $solutionRoot" -ForegroundColor Yellow
Set-Location $solutionRoot

# Check if dotnet CLI is available
Write-Host ""
Write-Host "Checking .NET SDK..." -ForegroundColor Green
try {
    $dotnetVersion = dotnet --version
    Write-Host "✓ .NET SDK Version: $dotnetVersion" -ForegroundColor Green
}
catch {
    Write-Host "✗ ERROR: .NET SDK not found. Please install .NET 8.0 SDK or later." -ForegroundColor Red
    exit 1
}

# Check if EF Core tools are installed
Write-Host ""
Write-Host "Checking EF Core Tools..." -ForegroundColor Green
try {
    $efVersion = dotnet ef --version
    Write-Host "✓ EF Core Tools Version: $efVersion" -ForegroundColor Green
}
catch {
    Write-Host "✗ EF Core Tools not found. Installing..." -ForegroundColor Yellow
    dotnet tool install --global dotnet-ef
    Write-Host "✓ EF Core Tools installed successfully" -ForegroundColor Green
}

# Restore dependencies
Write-Host ""
Write-Host "Restoring NuGet packages..." -ForegroundColor Green
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ ERROR: Failed to restore NuGet packages" -ForegroundColor Red
    exit 1
}
Write-Host "✓ NuGet packages restored successfully" -ForegroundColor Green

# Build the project
Write-Host ""
Write-Host "Building project in $Configuration mode..." -ForegroundColor Green
dotnet build --configuration $Configuration --no-restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ ERROR: Build failed" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Build completed successfully" -ForegroundColor Green

# Generate migration bundle
Write-Host ""
Write-Host "Generating migration bundle..." -ForegroundColor Green
Write-Host "Output Directory: $Output" -ForegroundColor Yellow

# Create output directory if it doesn't exist
$outputPath = Join-Path $solutionRoot $Output
if (-not (Test-Path $outputPath)) {
    New-Item -ItemType Directory -Path $outputPath -Force | Out-Null
    Write-Host "✓ Created output directory: $outputPath" -ForegroundColor Green
}

# Generate the bundle
$bundlePath = Join-Path $outputPath "efbundle"
if ($IsWindows -or $env:OS -eq "Windows_NT") {
    $bundlePath += ".exe"
}

Write-Host ""
Write-Host "Generating bundle for runtime: automatic detection" -ForegroundColor Yellow
dotnet ef migrations bundle `
    --project $InfrastructureProject `
    --startup-project $StartupProject `
    --configuration $Configuration `
    --output $bundlePath `
    --force `
    --verbose

if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ ERROR: Failed to generate migration bundle" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "✓ Migration bundle generated successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "Bundle Location: $bundlePath" -ForegroundColor Cyan
Write-Host ""

# Display bundle information
if (Test-Path $bundlePath) {
    $bundleInfo = Get-Item $bundlePath
    Write-Host "Bundle Details:" -ForegroundColor Yellow
    Write-Host "  Size: $([math]::Round($bundleInfo.Length / 1MB, 2)) MB" -ForegroundColor White
    Write-Host "  Created: $($bundleInfo.CreationTime)" -ForegroundColor White
}

# Generate usage instructions
Write-Host ""
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "Usage Instructions" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "To apply migrations using this bundle:" -ForegroundColor Yellow
Write-Host ""
Write-Host "  Windows:" -ForegroundColor White
Write-Host "    $bundlePath --connection ""<connection-string>""" -ForegroundColor Gray
Write-Host ""
Write-Host "  Linux/macOS:" -ForegroundColor White
Write-Host "    chmod +x $bundlePath" -ForegroundColor Gray
Write-Host "    $bundlePath --connection ""<connection-string>""" -ForegroundColor Gray
Write-Host ""
Write-Host "Additional Options:" -ForegroundColor Yellow
Write-Host "  --verbose           Show detailed output" -ForegroundColor Gray
Write-Host "  --no-color          Disable colored output" -ForegroundColor Gray
Write-Host "  --help              Show help information" -ForegroundColor Gray
Write-Host ""

# Create a sample connection string file
$sampleConnectionPath = Join-Path $outputPath "sample-connection.txt"
$sampleConnection = @"
Sample Connection Strings:

Development (Local SQL Server):
Server=localhost;Database=CYCLE_STORE;Integrated Security=true;TrustServerCertificate=true;MultipleActiveResultSets=true

Production (SQL Server with credentials):
Server=your-server.database.windows.net;Database=CYCLE_STORE;User Id=your-username;Password=your-password;TrustServerCertificate=false;Encrypt=true;MultipleActiveResultSets=true

Azure SQL Database:
Server=tcp:your-server.database.windows.net,1433;Initial Catalog=CYCLE_STORE;Persist Security Info=False;User ID=your-username;Password=your-password;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;

IMPORTANT: Never commit actual connection strings to source control!
"@

Set-Content -Path $sampleConnectionPath -Value $sampleConnection
Write-Host "✓ Sample connection strings saved to: $sampleConnectionPath" -ForegroundColor Green
Write-Host ""

Write-Host "======================================" -ForegroundColor Cyan
Write-Host "Bundle Generation Complete!" -ForegroundColor Green
Write-Host "======================================" -ForegroundColor Cyan

# Return to original directory
Set-Location $currentDir
