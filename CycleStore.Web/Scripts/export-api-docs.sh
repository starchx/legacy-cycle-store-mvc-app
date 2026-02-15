#!/bin/bash

################################################################################
# CycleStore API Documentation Export Script
#
# This script exports OpenAPI/Swagger documentation and generates a Postman
# collection for API testing and distribution to API consumers.
#
# Prerequisites:
# - .NET 8.0 SDK installed
# - Application running (or will be started by this script)
# - Node.js installed (for Postman collection conversion)
# - openapi-to-postmanv2 npm package (optional, for advanced conversion)
#
# Usage:
#   ./export-api-docs.sh [options]
#
# Options:
#   --port <port>        Port to run the application (default: 5001)
#   --output <dir>       Output directory for exported files (default: ./api-docs-export)
#   --no-start           Don't start the application (assume already running)
#   --help              Show this help message
################################################################################

set -e  # Exit on error

# Default configuration
PORT=5001
OUTPUT_DIR="./api-docs-export"
START_APP=true
API_URL="https://localhost:${PORT}"
SWAGGER_JSON_URL="${API_URL}/swagger/v1/swagger.json"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Parse command line arguments
while [[ $# -gt 0 ]]; do
    case $1 in
        --port)
            PORT="$2"
            API_URL="https://localhost:${PORT}"
            SWAGGER_JSON_URL="${API_URL}/swagger/v1/swagger.json"
            shift 2
            ;;
        --output)
            OUTPUT_DIR="$2"
            shift 2
            ;;
        --no-start)
            START_APP=false
            shift
            ;;
        --help)
            cat << EOF
CycleStore API Documentation Export Script

Usage: $0 [options]

Options:
  --port <port>        Port to run the application (default: 5001)
  --output <dir>       Output directory for exported files (default: ./api-docs-export)
  --no-start           Don't start the application (assume already running)
  --help              Show this help message

Examples:
  $0                                    # Use defaults
  $0 --port 7001 --output ./docs        # Custom port and output
  $0 --no-start                         # Application already running

EOF
            exit 0
            ;;
        *)
            echo -e "${RED}Unknown option: $1${NC}"
            echo "Use --help for usage information"
            exit 1
            ;;
    esac
done

# Function to print colored messages
print_info() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

print_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# Function to check if application is running
check_app_running() {
    print_info "Checking if application is running at ${API_URL}..."
    if curl -k -s "${API_URL}/health" > /dev/null 2>&1; then
        print_success "Application is running"
        return 0
    else
        print_warning "Application is not running"
        return 1
    fi
}

# Function to start the application
start_app() {
    print_info "Starting CycleStore API on port ${PORT}..."

    cd "$(dirname "$0")/.." || exit 1

    # Start the application in the background
    dotnet run --urls="${API_URL}" > /dev/null 2>&1 &
    APP_PID=$!

    print_info "Waiting for application to start (PID: ${APP_PID})..."

    # Wait up to 30 seconds for the application to start
    for i in {1..30}; do
        if check_app_running; then
            print_success "Application started successfully"
            return 0
        fi
        sleep 1
    done

    print_error "Application failed to start within 30 seconds"
    kill $APP_PID 2>/dev/null || true
    exit 1
}

# Function to stop the application
stop_app() {
    if [ -n "$APP_PID" ]; then
        print_info "Stopping application (PID: ${APP_PID})..."
        kill $APP_PID 2>/dev/null || true
        wait $APP_PID 2>/dev/null || true
        print_success "Application stopped"
    fi
}

# Function to create output directory
create_output_dir() {
    print_info "Creating output directory: ${OUTPUT_DIR}"
    mkdir -p "${OUTPUT_DIR}"
}

# Function to export OpenAPI JSON specification
export_openapi_json() {
    print_info "Exporting OpenAPI JSON specification..."

    if curl -k -s "${SWAGGER_JSON_URL}" -o "${OUTPUT_DIR}/openapi.json"; then
        print_success "OpenAPI JSON exported to: ${OUTPUT_DIR}/openapi.json"

        # Pretty print JSON
        if command -v jq &> /dev/null; then
            jq '.' "${OUTPUT_DIR}/openapi.json" > "${OUTPUT_DIR}/openapi.pretty.json"
            mv "${OUTPUT_DIR}/openapi.pretty.json" "${OUTPUT_DIR}/openapi.json"
            print_success "JSON formatted with jq"
        fi

        return 0
    else
        print_error "Failed to export OpenAPI JSON"
        return 1
    fi
}

# Function to export OpenAPI YAML specification
export_openapi_yaml() {
    print_info "Exporting OpenAPI YAML specification..."

    if command -v yq &> /dev/null; then
        yq eval -P "${OUTPUT_DIR}/openapi.json" > "${OUTPUT_DIR}/openapi.yaml"
        print_success "OpenAPI YAML exported to: ${OUTPUT_DIR}/openapi.yaml"
    else
        print_warning "yq not found, skipping YAML export. Install with: brew install yq"
    fi
}

# Function to generate Postman collection
generate_postman_collection() {
    print_info "Generating Postman collection..."

    # Basic Postman collection structure
    cat > "${OUTPUT_DIR}/CycleStore-API.postman_collection.json" << 'EOF'
{
  "info": {
    "name": "CycleStore API v1.0",
    "description": "CycleStore API collection for testing and integration.\n\nBase URL: https://localhost:5001/api/v1\n\nAuthentication: JWT Bearer Token",
    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json",
    "version": "1.0.0"
  },
  "auth": {
    "type": "bearer",
    "bearer": [
      {
        "key": "token",
        "value": "{{jwt_token}}",
        "type": "string"
      }
    ]
  },
  "variable": [
    {
      "key": "base_url",
      "value": "https://localhost:5001/api/v1",
      "type": "string"
    },
    {
      "key": "jwt_token",
      "value": "",
      "type": "string"
    }
  ],
  "item": [
    {
      "name": "Products",
      "item": [
        {
          "name": "Get All Products",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{base_url}}/products?pageNumber=1&pageSize=10",
              "host": ["{{base_url}}"],
              "path": ["products"],
              "query": [
                {"key": "pageNumber", "value": "1"},
                {"key": "pageSize", "value": "10"},
                {"key": "sortBy", "value": "Name", "disabled": true},
                {"key": "sortOrder", "value": "asc", "disabled": true},
                {"key": "search", "value": "", "disabled": true},
                {"key": "category", "value": "", "disabled": true},
                {"key": "minPrice", "value": "", "disabled": true},
                {"key": "maxPrice", "value": "", "disabled": true}
              ]
            }
          }
        },
        {
          "name": "Get Product by ID",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{base_url}}/products/717",
              "host": ["{{base_url}}"],
              "path": ["products", "717"]
            }
          }
        },
        {
          "name": "Get Products by Category",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{base_url}}/products/category/1",
              "host": ["{{base_url}}"],
              "path": ["products", "category", "1"]
            }
          }
        },
        {
          "name": "Create Product",
          "request": {
            "auth": {"type": "bearer"},
            "method": "POST",
            "header": [{"key": "Content-Type", "value": "application/json"}],
            "body": {
              "mode": "raw",
              "raw": "{\n  \"name\": \"Mountain Bike Pro 3000\",\n  \"productNumber\": \"BK-M68B-42\",\n  \"listPrice\": 2499.99,\n  \"standardCost\": 1500.00,\n  \"subcategoryId\": 1,\n  \"description\": \"High-performance mountain bike\",\n  \"color\": \"Black\",\n  \"size\": \"42\",\n  \"weight\": 12.5,\n  \"sellStartDate\": \"2024-01-01T00:00:00Z\"\n}"
            },
            "url": {
              "raw": "{{base_url}}/products",
              "host": ["{{base_url}}"],
              "path": ["products"]
            }
          }
        },
        {
          "name": "Update Product",
          "request": {
            "auth": {"type": "bearer"},
            "method": "PUT",
            "header": [{"key": "Content-Type", "value": "application/json"}],
            "body": {
              "mode": "raw",
              "raw": "{\n  \"id\": 717,\n  \"name\": \"Mountain Bike Pro 3000 Updated\",\n  \"productNumber\": \"BK-M68B-42\",\n  \"listPrice\": 2599.99,\n  \"standardCost\": 1600.00,\n  \"subcategoryId\": 1\n}"
            },
            "url": {
              "raw": "{{base_url}}/products/717",
              "host": ["{{base_url}}"],
              "path": ["products", "717"]
            }
          }
        },
        {
          "name": "Delete Product",
          "request": {
            "auth": {"type": "bearer"},
            "method": "DELETE",
            "header": [],
            "url": {
              "raw": "{{base_url}}/products/717",
              "host": ["{{base_url}}"],
              "path": ["products", "717"]
            }
          }
        }
      ]
    },
    {
      "name": "Categories",
      "item": [
        {
          "name": "Get All Categories",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{base_url}}/categories",
              "host": ["{{base_url}}"],
              "path": ["categories"]
            }
          }
        },
        {
          "name": "Get Category by Name",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{base_url}}/categories/Bikes",
              "host": ["{{base_url}}"],
              "path": ["categories", "Bikes"]
            }
          }
        },
        {
          "name": "Get Subcategory by Name",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{base_url}}/categories/subcategories/Mountain%20Bikes",
              "host": ["{{base_url}}"],
              "path": ["categories", "subcategories", "Mountain Bikes"]
            }
          }
        }
      ]
    },
    {
      "name": "Health",
      "item": [
        {
          "name": "Health Check",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{base_url}}/../health",
              "host": ["{{base_url}}"],
              "path": ["..", "health"]
            }
          }
        }
      ]
    }
  ]
}
EOF

    print_success "Postman collection exported to: ${OUTPUT_DIR}/CycleStore-API.postman_collection.json"
}

# Function to generate Postman environment
generate_postman_environment() {
    print_info "Generating Postman environment..."

    cat > "${OUTPUT_DIR}/CycleStore-API.postman_environment.json" << EOF
{
  "name": "CycleStore API - Development",
  "values": [
    {
      "key": "base_url",
      "value": "https://localhost:5001/api/v1",
      "type": "default",
      "enabled": true
    },
    {
      "key": "jwt_token",
      "value": "",
      "type": "secret",
      "enabled": true
    }
  ]
}
EOF

    print_success "Postman environment exported to: ${OUTPUT_DIR}/CycleStore-API.postman_environment.json"
}

# Function to generate README for exported files
generate_readme() {
    print_info "Generating README for exported files..."

    cat > "${OUTPUT_DIR}/README.md" << EOF
# CycleStore API Documentation Export

Generated on: $(date +"%Y-%m-%d %H:%M:%S")

## Files in this directory

### OpenAPI Specification
- **openapi.json** - OpenAPI 3.0 specification in JSON format
- **openapi.yaml** - OpenAPI 3.0 specification in YAML format (if yq is installed)

### Postman Collection
- **CycleStore-API.postman_collection.json** - Postman collection with all API endpoints
- **CycleStore-API.postman_environment.json** - Postman environment variables

## How to Use

### Importing into Postman

1. Open Postman
2. Click **Import** button
3. Select **CycleStore-API.postman_collection.json**
4. Select **CycleStore-API.postman_environment.json**
5. Set the environment to "CycleStore API - Development"
6. If authentication is required, set the \`jwt_token\` variable

### Using OpenAPI Specification

The OpenAPI specification can be used with various tools:

- **Swagger UI**: Import into Swagger UI for interactive documentation
- **Swagger Editor**: Edit and validate the specification
- **Code Generation**: Generate client SDKs using openapi-generator
- **API Testing**: Import into tools like Insomnia, Paw, or Bruno

### Code Generation Examples

Generate a C# client:
\`\`\`bash
openapi-generator-cli generate -i openapi.json -g csharp -o ./csharp-client
\`\`\`

Generate a TypeScript client:
\`\`\`bash
openapi-generator-cli generate -i openapi.json -g typescript-axios -o ./typescript-client
\`\`\`

Generate a Python client:
\`\`\`bash
openapi-generator-cli generate -i openapi.json -g python -o ./python-client
\`\`\`

## API Information

- **Version**: 1.0.0
- **Base URL**: https://localhost:5001/api/v1
- **Documentation**: https://localhost:5001/api-docs
- **Authentication**: JWT Bearer Token

## Rate Limits

- 100 requests per minute per IP address
- 1000 requests per hour per authenticated user

## Support

For API support and questions:
- Email: api-support@cyclestore.com
- Documentation: https://api.cyclestore.com/docs

EOF

    print_success "README generated: ${OUTPUT_DIR}/README.md"
}

# Main execution
main() {
    print_info "=== CycleStore API Documentation Export ==="
    print_info "Port: ${PORT}"
    print_info "Output Directory: ${OUTPUT_DIR}"
    print_info ""

    # Create output directory
    create_output_dir

    # Check if we need to start the application
    if [ "$START_APP" = true ]; then
        if ! check_app_running; then
            start_app
            trap stop_app EXIT  # Ensure app is stopped on script exit
        fi
    else
        if ! check_app_running; then
            print_error "Application is not running. Start it or remove --no-start flag."
            exit 1
        fi
    fi

    # Export documentation
    if export_openapi_json; then
        export_openapi_yaml
        generate_postman_collection
        generate_postman_environment
        generate_readme

        print_success ""
        print_success "=== Export Complete ==="
        print_success "All files exported to: ${OUTPUT_DIR}"
        print_success ""
        print_info "Files created:"
        ls -lh "${OUTPUT_DIR}"
    else
        print_error "Export failed"
        exit 1
    fi
}

# Run main function
main
