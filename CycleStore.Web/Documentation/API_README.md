# CycleStore API Documentation

Welcome to the CycleStore API! This RESTful API provides comprehensive access to the CycleStore product catalog, built with Clean Architecture principles and modern ASP.NET Core 8.0.

## 🚀 Quick Start

### Base URL

**Development:**
```
https://localhost:5001/api/v1
```

**Production:**
```
https://api.cyclestore.com/api/v1
```

### Interactive Documentation

Visit the interactive Swagger UI documentation:
- **Development**: https://localhost:5001/api-docs
- **Production**: https://api.cyclestore.com/api-docs

### Your First Request

```bash
# Get all products
curl -X GET "https://localhost:5001/api/v1/products?pageNumber=1&pageSize=10" -H "accept: application/json"

# Get a specific product
curl -X GET "https://localhost:5001/api/v1/products/717" -H "accept: application/json"

# Get all categories
curl -X GET "https://localhost:5001/api/v1/categories" -H "accept: application/json"
```

## 📚 Available Resources

### Products
Manage bicycle and cycling accessory products.

| Endpoint | Method | Description | Auth Required |
|----------|--------|-------------|---------------|
| `/api/v1/products` | GET | Get all products (paginated) | ❌ |
| `/api/v1/products/{id}` | GET | Get product by ID | ❌ |
| `/api/v1/products/category/{categoryId}` | GET | Get products by category | ❌ |
| `/api/v1/products` | POST | Create new product | ✅ |
| `/api/v1/products/{id}` | PUT | Update product | ✅ |
| `/api/v1/products/{id}` | DELETE | Delete product | ✅ |

### Categories
Browse product categories and subcategories.

| Endpoint | Method | Description | Auth Required |
|----------|--------|-------------|---------------|
| `/api/v1/categories` | GET | Get all main categories | ❌ |
| `/api/v1/categories/{name}` | GET | Get category by name | ❌ |
| `/api/v1/categories/subcategories/{name}` | GET | Get subcategory by name | ❌ |

## 🔐 Authentication

Protected endpoints require JWT Bearer token authentication.

### Obtaining a Token

```bash
POST /api/v1/auth/login
Content-Type: application/json

{
  "username": "user@example.com",
  "password": "your-password"
}
```

Response:
```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresAt": "2024-02-16T18:30:00Z",
    "refreshToken": "refresh_token_here"
  }
}
```

### Using the Token

Include the token in the Authorization header:

```bash
curl -X POST "https://localhost:5001/api/v1/products" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Mountain Bike Pro 3000",
    "productNumber": "BK-M68B-42",
    "listPrice": 2499.99,
    "subcategoryId": 1
  }'
```

## 📖 API Features

### Pagination

All list endpoints support pagination:

```bash
GET /api/v1/products?pageNumber=1&pageSize=10
```

**Query Parameters:**
- `pageNumber` (default: 1) - Page number (1-based)
- `pageSize` (default: 10, max: 100) - Items per page

**Response:**
```json
{
  "success": true,
  "data": [...],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 100,
  "totalPages": 10,
  "hasNextPage": true,
  "hasPreviousPage": false,
  "nextPageUrl": "/api/v1/products?pageNumber=2&pageSize=10"
}
```

### Sorting

Sort results by any field:

```bash
GET /api/v1/products?sortBy=Name&sortOrder=asc
```

**Query Parameters:**
- `sortBy` - Field name (Name, Price, Category, etc.)
- `sortOrder` - Sort direction: `asc` or `desc` (default: asc)

### Filtering

Filter results with multiple criteria:

```bash
GET /api/v1/products?search=mountain&category=Bikes&minPrice=100&maxPrice=1000
```

**Query Parameters:**
- `search` - Search term (searches name and description)
- `category` - Filter by category name
- `minPrice` - Minimum price (inclusive)
- `maxPrice` - Maximum price (inclusive)

### HATEOAS Links

Responses include links to related resources:

```json
{
  "success": true,
  "data": {
    "id": 717,
    "name": "Mountain Bike Pro 3000"
  },
  "links": {
    "self": "/api/v1/products/717",
    "update": "/api/v1/products/717",
    "delete": "/api/v1/products/717",
    "all-products": "/api/v1/products"
  }
}
```

## 📊 Response Format

### Success Response

```json
{
  "success": true,
  "data": { /* response data */ },
  "message": "Operation completed successfully",
  "timestamp": "2024-02-16T10:30:00Z",
  "correlationId": "550e8400-e29b-41d4-a716-446655440000",
  "apiVersion": "1.0"
}
```

### Error Response

```json
{
  "success": false,
  "message": "Product not found",
  "detail": "Product with ID 123 does not exist",
  "statusCode": 404,
  "errorCode": "PRODUCT_NOT_FOUND",
  "timestamp": "2024-02-16T10:30:00Z",
  "correlationId": "550e8400-e29b-41d4-a716-446655440000",
  "path": "/api/v1/products/123"
}
```

### Validation Error Response

```json
{
  "success": false,
  "message": "One or more validation errors occurred",
  "statusCode": 400,
  "errorCode": "VALIDATION_ERROR",
  "errors": {
    "Name": ["Product name is required"],
    "Price": ["Price must be greater than 0"]
  },
  "errorCount": 2
}
```

## 🚦 HTTP Status Codes

| Code | Meaning |
|------|---------|
| 200 | OK - Request succeeded |
| 201 | Created - Resource created successfully |
| 204 | No Content - Request succeeded, no response body |
| 400 | Bad Request - Invalid input or validation error |
| 401 | Unauthorized - Authentication required |
| 403 | Forbidden - Insufficient permissions |
| 404 | Not Found - Resource doesn't exist |
| 409 | Conflict - Resource already exists |
| 429 | Too Many Requests - Rate limit exceeded |
| 500 | Internal Server Error - Unexpected error |

## ⚡ Rate Limiting

### Default Limits

- **Anonymous users**: 100 requests per minute per IP
- **Authenticated users**: 1,000 requests per hour

### Rate Limit Headers

```
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 95
X-RateLimit-Reset: 2024-02-16T10:31:00Z
```

### Rate Limit Exceeded

When you exceed the rate limit, you'll receive a `429 Too Many Requests` response:

```json
{
  "success": false,
  "message": "Rate limit exceeded",
  "statusCode": 429,
  "metadata": {
    "retryAfter": 30,
    "limit": 100,
    "window": "1 minute"
  }
}
```

## 🔍 Correlation IDs

Every request is assigned a correlation ID for tracking and debugging.

### Request Header (Optional)
```
X-Correlation-ID: 550e8400-e29b-41d4-a716-446655440000
```

### Response Header
```
X-Correlation-ID: 550e8400-e29b-41d4-a716-446655440000
```

Include this ID when reporting issues or contacting support.

## 📦 Client SDKs

### Generate Your Own Client

Use the OpenAPI specification to generate clients in your preferred language:

```bash
# Export OpenAPI spec
./Scripts/export-api-docs.sh

# Generate C# client
openapi-generator-cli generate -i openapi.json -g csharp -o ./csharp-client

# Generate TypeScript client
openapi-generator-cli generate -i openapi.json -g typescript-axios -o ./ts-client

# Generate Python client
openapi-generator-cli generate -i openapi.json -g python -o ./python-client
```

## 🧪 Testing with Postman

1. Download the Postman collection and environment:
   ```bash
   ./Scripts/export-api-docs.sh
   ```

2. Import into Postman:
   - Collection: `CycleStore-API.postman_collection.json`
   - Environment: `CycleStore-API.postman_environment.json`

3. Set environment variables:
   - `base_url`: API base URL
   - `jwt_token`: Your JWT token (if authentication required)

## 📈 Health Checks

Monitor API health and dependencies:

```bash
# Overall health
GET /health

# Liveness probe (basic check)
GET /health/live

# Readiness probe (includes dependencies)
GET /health/ready
```

## 🏗️ Architecture

The CycleStore API is built with **Clean Architecture** principles:

- **Presentation Layer** (Web): Controllers, middleware, filters
- **Application Layer**: CQRS with MediatR, business logic
- **Domain Layer**: Entities, value objects, domain services
- **Infrastructure Layer**: Data access, external services

### Key Technologies

- **.NET 8.0**: Latest .NET framework
- **ASP.NET Core**: Web API framework
- **Entity Framework Core**: ORM for data access
- **MediatR**: CQRS pattern implementation
- **FluentValidation**: Input validation
- **Serilog**: Structured logging
- **Redis**: Distributed caching
- **JWT**: Authentication
- **Swagger/OpenAPI**: API documentation

## 📚 Additional Documentation

- [API Conventions](./API_CONVENTIONS.md) - Detailed API standards and best practices
- [API Changelog](./API_CHANGELOG.md) - Version history and breaking changes
- [Interactive Documentation](https://localhost:5001/api-docs) - Swagger UI

## 🐛 Common Issues

### HTTPS Certificate Errors

For development, trust the .NET development certificate:

```bash
dotnet dev-certs https --trust
```

### CORS Issues

If making requests from a browser, ensure your origin is allowed in CORS configuration.

### 401 Unauthorized

- Verify your JWT token is valid and not expired
- Ensure the token is included in the `Authorization` header
- Check that you have the required role/permissions

### 429 Rate Limit Exceeded

- Wait for the rate limit window to reset (check `X-RateLimit-Reset` header)
- Implement exponential backoff in your client
- Consider requesting a higher rate limit for your use case

## 💬 Support

### Getting Help

- **Documentation**: https://api.cyclestore.com/docs
- **Email Support**: api-support@cyclestore.com
- **GitHub Issues**: https://github.com/cyclestore/api/issues
- **Status Page**: https://status.cyclestore.com

### Reporting Issues

When reporting issues, please include:
1. Correlation ID from the response
2. Request details (method, URL, headers, body)
3. Expected vs actual behavior
4. Steps to reproduce

## 📜 License

This API is proprietary software. Contact us for licensing information.

## 🔄 API Versioning

Current version: **v1.0**

- Breaking changes result in a new major version
- Deprecated versions supported for 12 months
- Subscribe to our mailing list for version announcements

---

**Last Updated**: 2024-02-16
**API Version**: 1.0.0
**Status**: ✅ Stable
