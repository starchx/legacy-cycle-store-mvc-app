#!/bin/bash

##############################################################################
# CycleStore Deployment Script
#
# This script assists with deploying the CycleStore application to Azure
# It can be used for manual deployments or as a reference for CI/CD pipelines
##############################################################################

set -e  # Exit on error
set -u  # Exit on undefined variable

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Configuration
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(dirname "$SCRIPT_DIR")"
SOLUTION_FILE="$PROJECT_ROOT/CycleStore.sln"
WEB_PROJECT="$PROJECT_ROOT/CycleStore.Web/CycleStore.Web.csproj"

# Default values
ENVIRONMENT="${ENVIRONMENT:-development}"
RESOURCE_GROUP="${RESOURCE_GROUP:-cyclestore-${ENVIRONMENT}-rg}"
APP_NAME="${APP_NAME:-cyclestore-${ENVIRONMENT}-app}"
CONFIGURATION="${CONFIGURATION:-Release}"

##############################################################################
# Helper Functions
##############################################################################

log_info() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

log_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
}

log_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

log_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

check_prerequisites() {
    log_info "Checking prerequisites..."

    # Check dotnet
    if ! command -v dotnet &> /dev/null; then
        log_error ".NET SDK not found. Please install .NET 8.0 SDK."
        exit 1
    fi

    # Check Azure CLI
    if ! command -v az &> /dev/null; then
        log_error "Azure CLI not found. Please install Azure CLI."
        exit 1
    fi

    # Check if logged in to Azure
    if ! az account show &> /dev/null; then
        log_error "Not logged in to Azure. Please run 'az login'."
        exit 1
    fi

    log_success "All prerequisites met"
}

build_solution() {
    log_info "Building solution..."

    cd "$PROJECT_ROOT"

    # Restore packages
    dotnet restore "$SOLUTION_FILE"

    # Build solution
    dotnet build "$SOLUTION_FILE" \
        --configuration "$CONFIGURATION" \
        --no-restore

    log_success "Solution built successfully"
}

run_tests() {
    log_info "Running tests..."

    cd "$PROJECT_ROOT"

    # Run all tests
    dotnet test "$SOLUTION_FILE" \
        --configuration "$CONFIGURATION" \
        --no-build \
        --verbosity normal

    log_success "All tests passed"
}

publish_application() {
    log_info "Publishing application..."

    local publish_dir="$PROJECT_ROOT/publish"

    # Clean previous publish
    rm -rf "$publish_dir"

    # Publish web project
    dotnet publish "$WEB_PROJECT" \
        --configuration "$CONFIGURATION" \
        --output "$publish_dir" \
        --no-build \
        /p:UseAppHost=false

    # Create deployment package
    cd "$publish_dir"
    zip -r ../deploy.zip . > /dev/null

    log_success "Application published to $publish_dir"
}

run_migrations() {
    log_info "Running database migrations..."

    # Install EF Core tools if not present
    if ! dotnet tool list -g | grep -q dotnet-ef; then
        dotnet tool install --global dotnet-ef
    fi

    # Get connection string from Azure Key Vault or environment
    local connection_string="${DB_CONNECTION_STRING:-}"

    if [ -z "$connection_string" ]; then
        log_warning "No connection string provided. Skipping migrations."
        log_warning "Set DB_CONNECTION_STRING environment variable to run migrations."
        return
    fi

    # Run migrations
    dotnet ef database update \
        --project "$PROJECT_ROOT/CycleStore.Infrastructure" \
        --startup-project "$PROJECT_ROOT/CycleStore.Web" \
        --connection "$connection_string"

    log_success "Database migrations completed"
}

deploy_to_azure() {
    log_info "Deploying to Azure App Service..."

    local deploy_package="$PROJECT_ROOT/deploy.zip"

    if [ ! -f "$deploy_package" ]; then
        log_error "Deployment package not found. Run publish first."
        exit 1
    fi

    # Deploy to App Service
    az webapp deployment source config-zip \
        --resource-group "$RESOURCE_GROUP" \
        --name "$APP_NAME" \
        --src "$deploy_package"

    log_success "Deployed to Azure App Service"
}

restart_app_service() {
    log_info "Restarting App Service..."

    az webapp restart \
        --resource-group "$RESOURCE_GROUP" \
        --name "$APP_NAME"

    log_success "App Service restarted"
}

run_smoke_tests() {
    log_info "Running smoke tests..."

    # Get app URL
    local app_url=$(az webapp show \
        --resource-group "$RESOURCE_GROUP" \
        --name "$APP_NAME" \
        --query "defaultHostName" \
        --output tsv)

    local full_url="https://${app_url}"

    log_info "Testing URL: $full_url"

    # Wait for app to start
    sleep 30

    # Test health endpoint
    if curl -f -s "${full_url}/health" > /dev/null; then
        log_success "Health check passed"
    else
        log_error "Health check failed"
        exit 1
    fi

    # Test readiness endpoint
    if curl -f -s "${full_url}/health/ready" > /dev/null; then
        log_success "Readiness check passed"
    else
        log_error "Readiness check failed"
        exit 1
    fi

    log_success "All smoke tests passed"
}

deploy_with_slot_swap() {
    log_info "Deploying with blue-green slot swap..."

    local slot_name="blue"

    # Deploy to slot
    log_info "Deploying to slot: $slot_name"
    az webapp deployment source config-zip \
        --resource-group "$RESOURCE_GROUP" \
        --name "$APP_NAME" \
        --slot "$slot_name" \
        --src "$PROJECT_ROOT/deploy.zip"

    # Test slot
    local slot_url=$(az webapp show \
        --resource-group "$RESOURCE_GROUP" \
        --name "$APP_NAME" \
        --slot "$slot_name" \
        --query "defaultHostName" \
        --output tsv)

    log_info "Testing slot: https://${slot_url}"
    sleep 30

    if curl -f -s "https://${slot_url}/health" > /dev/null; then
        log_success "Slot health check passed"
    else
        log_error "Slot health check failed"
        exit 1
    fi

    # Swap slots
    log_info "Swapping slots..."
    az webapp deployment slot swap \
        --resource-group "$RESOURCE_GROUP" \
        --name "$APP_NAME" \
        --slot "$slot_name" \
        --target-slot production

    log_success "Slot swap completed"
}

show_usage() {
    cat << EOF
Usage: $0 [COMMAND] [OPTIONS]

Commands:
    build           Build the solution
    test            Run tests
    publish         Publish application
    migrate         Run database migrations
    deploy          Deploy to Azure App Service
    deploy-swap     Deploy with blue-green slot swap
    full            Run full deployment (build, test, publish, migrate, deploy)
    rollback        Rollback to previous deployment
    help            Show this help message

Options:
    --environment   Target environment (development, staging, production)
    --skip-tests    Skip running tests
    --skip-migrate  Skip database migrations

Environment Variables:
    ENVIRONMENT         Target environment (default: development)
    RESOURCE_GROUP      Azure resource group
    APP_NAME            Azure App Service name
    DB_CONNECTION_STRING Database connection string for migrations

Examples:
    # Deploy to development
    $0 full --environment development

    # Deploy to production with slot swap
    $0 deploy-swap --environment production

    # Just run migrations
    DB_CONNECTION_STRING="..." $0 migrate
EOF
}

##############################################################################
# Main Script
##############################################################################

main() {
    local command="${1:-help}"
    shift || true

    local skip_tests=false
    local skip_migrate=false

    # Parse options
    while [[ $# -gt 0 ]]; do
        case $1 in
            --environment)
                ENVIRONMENT="$2"
                RESOURCE_GROUP="cyclestore-${ENVIRONMENT}-rg"
                APP_NAME="cyclestore-${ENVIRONMENT}-app"
                shift 2
                ;;
            --skip-tests)
                skip_tests=true
                shift
                ;;
            --skip-migrate)
                skip_migrate=true
                shift
                ;;
            *)
                log_error "Unknown option: $1"
                show_usage
                exit 1
                ;;
        esac
    done

    log_info "Starting deployment to ${ENVIRONMENT} environment"
    log_info "Resource Group: $RESOURCE_GROUP"
    log_info "App Name: $APP_NAME"

    case $command in
        build)
            check_prerequisites
            build_solution
            ;;
        test)
            check_prerequisites
            run_tests
            ;;
        publish)
            check_prerequisites
            build_solution
            publish_application
            ;;
        migrate)
            check_prerequisites
            run_migrations
            ;;
        deploy)
            check_prerequisites
            deploy_to_azure
            restart_app_service
            run_smoke_tests
            ;;
        deploy-swap)
            check_prerequisites
            deploy_with_slot_swap
            run_smoke_tests
            ;;
        full)
            check_prerequisites
            build_solution

            if [ "$skip_tests" = false ]; then
                run_tests
            else
                log_warning "Skipping tests"
            fi

            publish_application

            if [ "$skip_migrate" = false ]; then
                run_migrations
            else
                log_warning "Skipping migrations"
            fi

            if [ "$ENVIRONMENT" = "production" ]; then
                deploy_with_slot_swap
            else
                deploy_to_azure
                restart_app_service
            fi

            run_smoke_tests
            log_success "Full deployment completed successfully!"
            ;;
        rollback)
            check_prerequisites
            log_info "Rolling back deployment..."
            az webapp deployment slot swap \
                --resource-group "$RESOURCE_GROUP" \
                --name "$APP_NAME" \
                --slot blue \
                --target-slot production
            log_success "Rollback completed"
            ;;
        help|*)
            show_usage
            ;;
    esac
}

# Run main function with all arguments
main "$@"
