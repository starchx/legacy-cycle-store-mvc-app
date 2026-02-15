#!/bin/bash

# =============================================
# Script: Generate EF Core Migration Bundle
# Purpose: Create a self-contained executable for applying migrations in production
# Usage: ./generate-migration-bundle.sh [release|debug] [output-path]
# =============================================

set -e  # Exit on error

CONFIGURATION="${1:-Release}"
OUTPUT="${2:-./publish/efbundle}"
PROJECT_PATH="../../.."
STARTUP_PROJECT="CycleStore.Web"
INFRASTRUCTURE_PROJECT="CycleStore.Infrastructure"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

echo -e "${CYAN}======================================${NC}"
echo -e "${CYAN}EF Core Migration Bundle Generator${NC}"
echo -e "${CYAN}======================================${NC}"
echo ""

# Validate that we're in the correct directory
CURRENT_DIR=$(pwd)
echo -e "${YELLOW}Current Directory: $CURRENT_DIR${NC}"

# Navigate to the solution root
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SOLUTION_ROOT="$(cd "$SCRIPT_DIR/$PROJECT_PATH" && pwd)"
echo -e "${YELLOW}Solution Root: $SOLUTION_ROOT${NC}"
cd "$SOLUTION_ROOT"

# Check if dotnet CLI is available
echo ""
echo -e "${GREEN}Checking .NET SDK...${NC}"
if command -v dotnet &> /dev/null; then
    DOTNET_VERSION=$(dotnet --version)
    echo -e "${GREEN}✓ .NET SDK Version: $DOTNET_VERSION${NC}"
else
    echo -e "${RED}✗ ERROR: .NET SDK not found. Please install .NET 8.0 SDK or later.${NC}"
    exit 1
fi

# Check if EF Core tools are installed
echo ""
echo -e "${GREEN}Checking EF Core Tools...${NC}"
if dotnet ef --version &> /dev/null; then
    EF_VERSION=$(dotnet ef --version)
    echo -e "${GREEN}✓ EF Core Tools Version: $EF_VERSION${NC}"
else
    echo -e "${YELLOW}✗ EF Core Tools not found. Installing...${NC}"
    dotnet tool install --global dotnet-ef
    echo -e "${GREEN}✓ EF Core Tools installed successfully${NC}"
fi

# Restore dependencies
echo ""
echo -e "${GREEN}Restoring NuGet packages...${NC}"
if dotnet restore; then
    echo -e "${GREEN}✓ NuGet packages restored successfully${NC}"
else
    echo -e "${RED}✗ ERROR: Failed to restore NuGet packages${NC}"
    exit 1
fi

# Build the project
echo ""
echo -e "${GREEN}Building project in $CONFIGURATION mode...${NC}"
if dotnet build --configuration "$CONFIGURATION" --no-restore; then
    echo -e "${GREEN}✓ Build completed successfully${NC}"
else
    echo -e "${RED}✗ ERROR: Build failed${NC}"
    exit 1
fi

# Generate migration bundle
echo ""
echo -e "${GREEN}Generating migration bundle...${NC}"
echo -e "${YELLOW}Output Directory: $OUTPUT${NC}"

# Create output directory if it doesn't exist
OUTPUT_PATH="$SOLUTION_ROOT/$OUTPUT"
if [ ! -d "$OUTPUT_PATH" ]; then
    mkdir -p "$OUTPUT_PATH"
    echo -e "${GREEN}✓ Created output directory: $OUTPUT_PATH${NC}"
fi

# Determine the bundle name based on OS
BUNDLE_PATH="$OUTPUT_PATH/efbundle"

echo ""
echo -e "${YELLOW}Generating bundle for current runtime...${NC}"
if dotnet ef migrations bundle \
    --project "$INFRASTRUCTURE_PROJECT" \
    --startup-project "$STARTUP_PROJECT" \
    --configuration "$CONFIGURATION" \
    --output "$BUNDLE_PATH" \
    --force \
    --verbose; then
    echo ""
    echo -e "${GREEN}✓ Migration bundle generated successfully!${NC}"
else
    echo -e "${RED}✗ ERROR: Failed to generate migration bundle${NC}"
    exit 1
fi

echo ""
echo -e "${CYAN}Bundle Location: $BUNDLE_PATH${NC}"
echo ""

# Display bundle information
if [ -f "$BUNDLE_PATH" ]; then
    BUNDLE_SIZE=$(du -h "$BUNDLE_PATH" | cut -f1)
    echo -e "${YELLOW}Bundle Details:${NC}"
    echo -e "  Size: $BUNDLE_SIZE"
    echo -e "  Created: $(date)"

    # Make the bundle executable
    chmod +x "$BUNDLE_PATH"
    echo -e "${GREEN}✓ Made bundle executable${NC}"
fi

# Generate usage instructions
echo ""
echo -e "${CYAN}======================================${NC}"
echo -e "${CYAN}Usage Instructions${NC}"
echo -e "${CYAN}======================================${NC}"
echo ""
echo -e "${YELLOW}To apply migrations using this bundle:${NC}"
echo ""
echo -e "  $BUNDLE_PATH --connection \"<connection-string>\""
echo ""
echo -e "${YELLOW}Additional Options:${NC}"
echo -e "  --verbose           Show detailed output"
echo -e "  --no-color          Disable colored output"
echo -e "  --help              Show help information"
echo ""

# Create a sample connection string file
SAMPLE_CONNECTION_PATH="$OUTPUT_PATH/sample-connection.txt"
cat > "$SAMPLE_CONNECTION_PATH" << 'EOF'
Sample Connection Strings:

Development (Local SQL Server):
Server=localhost;Database=CYCLE_STORE;Integrated Security=true;TrustServerCertificate=true;MultipleActiveResultSets=true

Production (SQL Server with credentials):
Server=your-server.database.windows.net;Database=CYCLE_STORE;User Id=your-username;Password=your-password;TrustServerCertificate=false;Encrypt=true;MultipleActiveResultSets=true

Azure SQL Database:
Server=tcp:your-server.database.windows.net,1433;Initial Catalog=CYCLE_STORE;Persist Security Info=False;User ID=your-username;Password=your-password;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;

IMPORTANT: Never commit actual connection strings to source control!
EOF

echo -e "${GREEN}✓ Sample connection strings saved to: $SAMPLE_CONNECTION_PATH${NC}"
echo ""

echo -e "${CYAN}======================================${NC}"
echo -e "${GREEN}Bundle Generation Complete!${NC}"
echo -e "${CYAN}======================================${NC}"

# Return to original directory
cd "$CURRENT_DIR"
