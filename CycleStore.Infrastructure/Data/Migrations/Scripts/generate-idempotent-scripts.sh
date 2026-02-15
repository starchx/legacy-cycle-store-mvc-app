#!/bin/bash

# =============================================
# Script: Generate Idempotent SQL Migration Scripts
# Purpose: Create SQL scripts that can be safely run multiple times
# Usage: ./generate-idempotent-scripts.sh [from-migration] [to-migration] [output-path]
# =============================================

set -e  # Exit on error

FROM="${1:-0}"
TO="${2:-}"
OUTPUT="${3:-./sql-scripts}"
PROJECT_PATH="../../.."
STARTUP_PROJECT="CycleStore.Web"
INFRASTRUCTURE_PROJECT="CycleStore.Infrastructure"

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
WHITE='\033[1;37m'
NC='\033[0m'

echo -e "${CYAN}======================================${NC}"
echo -e "${CYAN}Idempotent SQL Script Generator${NC}"
echo -e "${CYAN}======================================${NC}"
echo ""

# Navigate to solution root
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SOLUTION_ROOT="$(cd "$SCRIPT_DIR/$PROJECT_PATH" && pwd)"
echo -e "${YELLOW}Solution Root: $SOLUTION_ROOT${NC}"
cd "$SOLUTION_ROOT"

# Check dependencies
echo ""
echo -e "${GREEN}Checking .NET SDK and EF Core Tools...${NC}"
if ! command -v dotnet &> /dev/null; then
    echo -e "${RED}✗ ERROR: .NET SDK not found${NC}"
    exit 1
fi

DOTNET_VERSION=$(dotnet --version)
echo -e "${GREEN}✓ .NET SDK Version: $DOTNET_VERSION${NC}"

if ! dotnet ef --version &> /dev/null; then
    echo -e "${RED}✗ ERROR: EF Core Tools not found${NC}"
    exit 1
fi

EF_VERSION=$(dotnet ef --version)
echo -e "${GREEN}✓ EF Core Tools Version: $EF_VERSION${NC}"

# Create output directory
OUTPUT_PATH="$SOLUTION_ROOT/$OUTPUT"
if [ ! -d "$OUTPUT_PATH" ]; then
    mkdir -p "$OUTPUT_PATH"
    echo -e "${GREEN}✓ Created output directory: $OUTPUT_PATH${NC}"
fi

echo ""
echo -e "${GREEN}Generating idempotent SQL scripts...${NC}"
echo -e "  ${YELLOW}From Migration: $FROM${NC}"
echo -e "  ${YELLOW}To Migration: $([ -z "$TO" ] && echo "Latest" || echo "$TO")${NC}"

# Build the command for idempotent script
SCRIPT_CMD="dotnet ef migrations script \
    --project $INFRASTRUCTURE_PROJECT \
    --startup-project $STARTUP_PROJECT \
    --idempotent \
    --output \"$OUTPUT_PATH/migrations-idempotent.sql\""

if [ "$FROM" != "0" ]; then
    SCRIPT_CMD="$SCRIPT_CMD --from $FROM"
fi

if [ -n "$TO" ]; then
    SCRIPT_CMD="$SCRIPT_CMD --to $TO"
fi

# Execute the command
echo ""
echo -e "${WHITE}Executing: $SCRIPT_CMD${NC}"
eval $SCRIPT_CMD

if [ $? -eq 0 ]; then
    echo ""
    echo -e "${GREEN}✓ Idempotent SQL script generated successfully!${NC}"
    echo -e "${CYAN}Script Location: $OUTPUT_PATH/migrations-idempotent.sql${NC}"
else
    echo -e "${RED}✗ ERROR: Failed to generate SQL scripts${NC}"
    exit 1
fi

# Generate standard (non-idempotent) script
echo ""
echo -e "${GREEN}Generating standard SQL script (non-idempotent)...${NC}"

STANDARD_CMD="dotnet ef migrations script \
    --project $INFRASTRUCTURE_PROJECT \
    --startup-project $STARTUP_PROJECT \
    --output \"$OUTPUT_PATH/migrations-standard.sql\""

if [ "$FROM" != "0" ]; then
    STANDARD_CMD="$STANDARD_CMD --from $FROM"
fi

if [ -n "$TO" ]; then
    STANDARD_CMD="$STANDARD_CMD --to $TO"
fi

eval $STANDARD_CMD

if [ $? -eq 0 ]; then
    echo -e "${GREEN}✓ Standard SQL script generated successfully!${NC}"
    echo -e "${CYAN}Script Location: $OUTPUT_PATH/migrations-standard.sql${NC}"
fi

# List all available migrations
echo ""
echo -e "${YELLOW}Available Migrations:${NC}"
dotnet ef migrations list --project $INFRASTRUCTURE_PROJECT --startup-project $STARTUP_PROJECT

# Create README
README_PATH="$OUTPUT_PATH/README.md"
cat > "$README_PATH" << EOF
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
2. Open the \`migrations-idempotent.sql\` file
3. Review the script contents
4. Execute the script
5. Verify the results

### Automated Deployment (CI/CD Pipeline)
\`\`\`bash
# Using sqlcmd
sqlcmd -S your-server -d CYCLE_STORE -U your-username -P your-password -i migrations-idempotent.sql

# Using Azure CLI
az sql db execute -s your-server -n CYCLE_STORE -u your-username -p your-password --file migrations-idempotent.sql
\`\`\`

### Validation
After applying migrations, verify the deployment:
\`\`\`sql
-- Check applied migrations
SELECT * FROM [__EFMigrationsHistory] ORDER BY MigrationId;

-- Verify table structure
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'Production'
ORDER BY TABLE_NAME;
\`\`\`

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
\`\`\`bash
# Generate all migrations
./generate-idempotent-scripts.sh

# Generate from a specific migration
./generate-idempotent-scripts.sh "20250101000000_InitialCreate"

# Generate up to a specific migration
./generate-idempotent-scripts.sh "0" "20250102000000_NextMigration"
\`\`\`

---
**Generated:** $(date '+%Y-%m-%d %H:%M:%S')
**EF Core Migration Tool Version:** $(dotnet ef --version)
EOF

echo ""
echo -e "${GREEN}✓ README.md created in output directory${NC}"

echo ""
echo -e "${CYAN}======================================${NC}"
echo -e "${GREEN}Script Generation Complete!${NC}"
echo -e "${CYAN}======================================${NC}"
echo ""
echo -e "${YELLOW}Next Steps:${NC}"
echo -e "${WHITE}1. Review the generated SQL scripts${NC}"
echo -e "${WHITE}2. Test in a staging environment${NC}"
echo -e "${WHITE}3. Backup your production database${NC}"
echo -e "${WHITE}4. Apply migrations using the idempotent script${NC}"
echo ""
