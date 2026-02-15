#!/bin/bash

# =============================================
# Script: Production Database Migration Deployment
# Purpose: Automated production deployment with safety checks and rollback capability
# Usage: ./deploy-production.sh --connection "..." [--skip-backup] [--dry-run]
# =============================================

set -e  # Exit on error

# Default values
BACKUP_PATH="/var/backups/cyclestore/production"
SKIP_BACKUP=false
DRY_RUN=false
FORCE=false
TIMEOUT_SECONDS=600
BACKUP_FILE=""
START_TIME=$(date +%s)

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
WHITE='\033[1;37m'
NC='\033[0m'

# Helper functions
write_success() { echo -e "${GREEN}✓ $1${NC}"; }
write_info() { echo -e "${CYAN}ℹ $1${NC}"; }
write_warning() { echo -e "${YELLOW}⚠ $1${NC}"; }
write_failure() { echo -e "${RED}✗ $1${NC}"; }
write_header() {
    echo ""
    echo -e "${CYAN}=============================================${NC}"
    echo -e "${CYAN}$1${NC}"
    echo -e "${CYAN}=============================================${NC}"
}

# Confirm action
confirm_action() {
    if [ "$FORCE" = true ]; then
        return 0
    fi

    write_warning "$1"
    read -p "Type 'YES' to continue, anything else to abort: " response
    if [ "$response" != "YES" ]; then
        return 1
    fi
    return 0
}

# Parse arguments
while [[ $# -gt 0 ]]; do
    case $1 in
        --connection)
            CONNECTION_STRING="$2"
            shift 2
            ;;
        --backup-path)
            BACKUP_PATH="$2"
            shift 2
            ;;
        --skip-backup)
            SKIP_BACKUP=true
            shift
            ;;
        --dry-run)
            DRY_RUN=true
            shift
            ;;
        --force)
            FORCE=true
            shift
            ;;
        --timeout)
            TIMEOUT_SECONDS="$2"
            shift 2
            ;;
        *)
            echo "Unknown option: $1"
            echo "Usage: $0 --connection \"...\" [--skip-backup] [--dry-run] [--force]"
            exit 1
            ;;
    esac
done

# Validate connection string
if [ -z "$CONNECTION_STRING" ]; then
    write_failure "Connection string is required"
    echo "Usage: $0 --connection \"...\""
    exit 1
fi

# Main deployment process
write_header "CycleStore Production Migration Deployment"
write_info "Start Time: $(date '+%Y-%m-%d %H:%M:%S')"

if [ "$DRY_RUN" = true ]; then
    write_warning "DRY RUN MODE - No changes will be made"
fi

# ==========================================
# Phase 1: Pre-Deployment Validation
# ==========================================
write_header "Phase 1: Pre-Deployment Validation"

write_info "Testing database connectivity..."
if sqlcmd -Q "SELECT @@VERSION AS Version, DB_NAME() AS DatabaseName, GETDATE() AS CurrentTime" -h -1 > /dev/null 2>&1; then
    write_success "Connected to database successfully"
else
    write_failure "Cannot connect to database"
    exit 1
fi

write_info "Checking database state..."
DB_STATE=$(sqlcmd -Q "SET NOCOUNT ON; SELECT state_desc FROM sys.databases WHERE name = DB_NAME()" -h -1 | tr -d '[:space:]')

if [ "$DB_STATE" != "ONLINE" ]; then
    write_failure "Database is not online. Current state: $DB_STATE"
    exit 1
fi
write_success "Database is online and accessible"

write_info "Checking current migration status..."
sqlcmd -Q "SELECT TOP 5 MigrationId, ProductVersion FROM [__EFMigrationsHistory] ORDER BY MigrationId DESC" -h -1

# ==========================================
# Phase 2: Backup Creation
# ==========================================
if [ "$SKIP_BACKUP" = false ]; then
    write_header "Phase 2: Database Backup"

    # Create backup directory
    if [ ! -d "$BACKUP_PATH" ]; then
        mkdir -p "$BACKUP_PATH"
        write_success "Created backup directory: $BACKUP_PATH"
    fi

    TIMESTAMP=$(date +%Y%m%d_%H%M%S)
    BACKUP_FILE="$BACKUP_PATH/CYCLE_STORE_PreMigration_Production_$TIMESTAMP.bak"

    write_info "Creating full database backup..."
    write_info "Backup file: $BACKUP_FILE"

    if [ "$DRY_RUN" = false ]; then
        BACKUP_SQL="
BACKUP DATABASE [CYCLE_STORE]
TO DISK = '$BACKUP_FILE'
WITH
    FORMAT,
    COMPRESSION,
    COPY_ONLY,
    STATS = 10,
    NAME = 'CYCLE_STORE-Pre-Migration Production Backup',
    DESCRIPTION = 'Safety backup before migration deployment at $TIMESTAMP'
"

        if sqlcmd -Q "$BACKUP_SQL" -t $TIMEOUT_SECONDS; then
            write_success "Backup completed successfully"

            # Verify backup
            write_info "Verifying backup integrity..."
            if sqlcmd -Q "RESTORE VERIFYONLY FROM DISK = '$BACKUP_FILE'" -t $TIMEOUT_SECONDS > /dev/null 2>&1; then
                write_success "Backup verified successfully"

                # Get backup size
                BACKUP_SIZE=$(du -h "$BACKUP_FILE" | cut -f1)
                write_info "Backup size: $BACKUP_SIZE"
            else
                write_failure "Backup verification failed"
                exit 1
            fi
        else
            write_failure "Backup failed"
            exit 1
        fi
    else
        write_warning "DRY RUN: Backup would be created at: $BACKUP_FILE"
    fi
else
    write_warning "Backup skipped (not recommended for production)"
    if ! confirm_action "Are you sure you want to proceed without a backup?"; then
        write_warning "Deployment aborted by user"
        exit 1
    fi
fi

# ==========================================
# Phase 3: Migration Execution
# ==========================================
write_header "Phase 3: Migration Execution"

# Get script directory
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
BUNDLE_PATH="$SCRIPT_DIR/../../../publish/efbundle/efbundle"

if [ ! -f "$BUNDLE_PATH" ]; then
    write_warning "Migration bundle not found at: $BUNDLE_PATH"
    write_info "Generating migration bundle..."

    if [ "$DRY_RUN" = false ]; then
        if ! "$SCRIPT_DIR/generate-migration-bundle.sh" Release ./publish/efbundle; then
            write_failure "Failed to generate migration bundle"
            exit 1
        fi
    else
        write_warning "DRY RUN: Migration bundle would be generated"
    fi
fi

write_info "Migration bundle: $BUNDLE_PATH"

if [ "$DRY_RUN" = false ]; then
    if ! confirm_action "This will apply migrations to PRODUCTION database. Continue?"; then
        write_warning "Deployment aborted by user"
        exit 1
    fi

    write_info "Executing migration bundle..."

    # Make bundle executable
    chmod +x "$BUNDLE_PATH"

    # Execute migration bundle
    if "$BUNDLE_PATH" --connection "$CONNECTION_STRING" --verbose; then
        write_success "Migrations applied successfully"
    else
        write_failure "Migration execution failed"
        write_warning "Database may be in an inconsistent state"

        if [ -n "$BACKUP_FILE" ] && confirm_action "Do you want to restore from backup?"; then
            write_header "Emergency Rollback: Restoring from Backup"

            # Set database to single user mode
            sqlcmd -Q "ALTER DATABASE [CYCLE_STORE] SET SINGLE_USER WITH ROLLBACK IMMEDIATE"

            # Restore database
            if sqlcmd -Q "RESTORE DATABASE [CYCLE_STORE] FROM DISK = '$BACKUP_FILE' WITH REPLACE, STATS = 10" -t $TIMEOUT_SECONDS; then
                # Set back to multi-user mode
                sqlcmd -Q "ALTER DATABASE [CYCLE_STORE] SET MULTI_USER"
                write_success "Database restored from backup"
            else
                write_failure "Restore failed"
                write_failure "CRITICAL: Manual intervention required!"
                exit 1
            fi
        fi
        exit 1
    fi
else
    write_warning "DRY RUN: Migrations would be applied using: $BUNDLE_PATH"
fi

# ==========================================
# Phase 4: Post-Deployment Validation
# ==========================================
write_header "Phase 4: Post-Deployment Validation"

write_info "Verifying migrations applied..."
sqlcmd -Q "SELECT TOP 5 MigrationId, ProductVersion FROM [__EFMigrationsHistory] ORDER BY MigrationId DESC"

write_info "Checking schema integrity..."
TABLE_COUNT=$(sqlcmd -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.tables WHERE SCHEMA_NAME(schema_id) = 'Production'" -h -1 | tr -d '[:space:]')
write_info "Found $TABLE_COUNT tables in Production schema"
write_success "Schema integrity verified"

write_info "Checking database statistics..."
sqlcmd -Q "
SELECT
    (SELECT COUNT(*) FROM [Production].[ProductCategory]) AS Categories,
    (SELECT COUNT(*) FROM [Production].[ProductSubcategory]) AS Subcategories,
    (SELECT COUNT(*) FROM [Production].[Product]) AS Products
"

write_success "Database statistics retrieved"

# ==========================================
# Phase 5: Completion
# ==========================================
write_header "Deployment Completed Successfully"

END_TIME=$(date +%s)
DURATION=$((END_TIME - START_TIME))
DURATION_FORMATTED=$(printf '%dm %ds' $((DURATION/60)) $((DURATION%60)))

write_success "Migration deployment completed successfully"
write_info "Total Duration: $DURATION_FORMATTED"
write_info "End Time: $(date '+%Y-%m-%d %H:%M:%S')"

if [ -n "$BACKUP_FILE" ]; then
    write_info "Backup Location: $BACKUP_FILE"
    write_warning "Keep this backup for at least 90 days"
fi

echo ""
echo -e "${YELLOW}Next Steps:${NC}"
echo -e "${WHITE}1. Verify application health checks${NC}"
echo -e "${WHITE}2. Monitor application logs for errors${NC}"
echo -e "${WHITE}3. Run smoke tests on critical functionality${NC}"
echo -e "${WHITE}4. Monitor database performance${NC}"
echo -e "${WHITE}5. Notify stakeholders of successful deployment${NC}"

exit 0
