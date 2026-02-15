# CycleStore API Documentation

## Table of Contents

1. [Overview](#overview)
2. [Authentication](#authentication)
3. [API Versioning](#api-versioning)
4. [Common Response Format](#common-response-format)
5. [Error Handling](#error-handling)
6. [Rate Limiting](#rate-limiting)
7. [Products API](#products-api)
8. [Categories API](#categories-api)
9. [Health Checks](#health-checks)
10. [Pagination](#pagination)

## Overview

The CycleStore API is a RESTful web service providing access to product catalog and e-commerce functionality.

**Base URL**:
- Development: `https://localhost:5001`
- Production: `https://api.cyclestore.com`

**API Documentation**:
- Swagger UI: `/swagger`
- OpenAPI Spec: `/swagger/v1/swagger.json`

## Authentication

### Methods Supported

1. **JWT Bearer Token** (Recommended for users)
2. **API Key** (For service-to-service communication)

### JWT Authentication

**Obtain Token**:
```bash
POST /api/v1/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!"
}
```

**Response**:
```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresAt": "2024-02-16T15:00:00Z",
    "refreshToken": "refresh_token_here"
  }
}
```

**Using Token**:
```bash
GET /api/v1/products
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### API Key Authentication

**Using API Key**:
```bash
GET /api/v1/products
X-API-Key: your_api_key_here
```

## API Versioning

The API supports multiple versions via URL path.

**Format**: `/api/v{version}/{resource}`

**Supported Versions**:
- **v1**: Current stable version
- **v2**: Beta features

**Example**:
```
GET /api/v1/products    # Version 1
GET /api/v2/products    # Version 2
```

## Common Response Format

All API responses follow a consistent format.

### Success Response

```json
{
  "success": true,
  "data": {
    // Response data here
  },
  "message": "Request completed successfully",
  "timestamp": "2024-02-16T12:00:00Z",
  "correlationId": "abc123",
  "apiVersion": "1.0"
}
```

### Success Response with Pagination

```json
{
  "success": true,
  "data": {
    "items": [...],
    "pageNumber": 1,
    "pageSize": 20,
    "totalPages": 5,
    "totalCount": 95,
    "hasNextPage": true,
    "hasPreviousPage": false
  },
  "links": {
    "self": "/api/v1/products?pageNumber=1&pageSize=20",
    "next": "/api/v1/products?pageNumber=2&pageSize=20",
    "first": "/api/v1/products?pageNumber=1&pageSize=20",
    "last": "/api/v1/products?pageNumber=5&pageSize=20"
  }
}
```

## Error Handling

### Error Response Format

```json
{
  "success": false,
  "error": {
    "code": "PRODUCT_NOT_FOUND",
    "message": "Product with ID 999 was not found",
    "details": [],
    "timestamp": "2024-02-16T12:00:00Z",
    "correlationId": "abc123",
    "path": "/api/v1/products/999"
  }
}
```

### HTTP Status Codes

| Status Code | Description | When Used |
|-------------|-------------|-----------|
| 200 OK | Success | Successful GET, PUT, PATCH |
| 201 Created | Resource created | Successful POST |
| 204 No Content | Success, no content | Successful DELETE |
| 400 Bad Request | Invalid input | Validation errors |
| 401 Unauthorized | Authentication required | Missing/invalid token |
| 403 Forbidden | Insufficient permissions | Authorization failure |
| 404 Not Found | Resource not found | Invalid resource ID |
| 429 Too Many Requests | Rate limit exceeded | Too many requests |
| 500 Internal Server Error | Server error | Unexpected server error |

### Error Codes

| Error Code | HTTP Status | Description |
|------------|-------------|-------------|
| VALIDATION_ERROR | 400 | Input validation failed |
| PRODUCT_NOT_FOUND | 404 | Product doesn't exist |
| CATEGORY_NOT_FOUND | 404 | Category doesn't exist |
| UNAUTHORIZED | 401 | Authentication required |
| FORBIDDEN | 403 | Insufficient permissions |
| RATE_LIMIT_EXCEEDED | 429 | Too many requests |
| INTERNAL_ERROR | 500 | Server error |

## Rate Limiting

**Limits**:
- **Anonymous**: 100 requests per hour
- **Authenticated**: 1000 requests per hour
- **API Key**: 5000 requests per hour

**Rate Limit Headers**:
```
X-Rate-Limit-Limit: 1000
X-Rate-Limit-Remaining: 995
X-Rate-Limit-Reset: 2024-02-16T13:00:00Z
```

**Rate Limit Exceeded Response**:
```json
{
  "success": false,
  "error": {
    "code": "RATE_LIMIT_EXCEEDED",
    "message": "Rate limit exceeded. Try again in 15 minutes.",
    "retryAfter": "2024-02-16T13:00:00Z"
  }
}
```

## Products API

### Get All Products

**Endpoint**: `GET /api/v1/products`

**Query Parameters**:
| Parameter | Type | Required | Default | Description |
|-----------|------|----------|---------|-------------|
| pageNumber | int | No | 1 | Page number |
| pageSize | int | No | 20 | Items per page (max 100) |
| searchTerm | string | No | - | Search in name/description |
| categoryId | int | No | - | Filter by category |
| subcategoryId | int | No | - | Filter by subcategory |
| minPrice | decimal | No | - | Minimum price filter |
| maxPrice | decimal | No | - | Maximum price filter |
| sortBy | string | No | name | Sort field (name, price) |
| sortOrder | string | No | asc | Sort order (asc, desc) |

**Example Request**:
```bash
GET /api/v1/products?pageNumber=1&pageSize=20&categoryId=1&sortBy=price&sortOrder=asc
Authorization: Bearer {token}
```

**Example Response**:
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "productId": 1,
        "name": "Mountain Bike Elite",
        "productNumber": "MB-001",
        "color": "Red",
        "listPrice": 2999.99,
        "standardCost": 1800.00,
        "categoryName": "Bikes",
        "subcategoryName": "Mountain Bikes",
        "isAvailable": true,
        "sellStartDate": "2024-01-01T00:00:00Z"
      }
    ],
    "pageNumber": 1,
    "pageSize": 20,
    "totalCount": 150,
    "totalPages": 8,
    "hasNextPage": true,
    "hasPreviousPage": false
  }
}
```

---

### Get Product by ID

**Endpoint**: `GET /api/v1/products/{id}`

**Path Parameters**:
- `id` (int, required): Product ID

**Example Request**:
```bash
GET /api/v1/products/1
Authorization: Bearer {token}
```

**Success Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "productId": 1,
    "name": "Mountain Bike Elite",
    "productNumber": "MB-001",
    "color": "Red",
    "listPrice": 2999.99,
    "standardCost": 1800.00,
    "size": "L",
    "weight": 28.5,
    "categoryId": 1,
    "categoryName": "Bikes",
    "subcategoryId": 1,
    "subcategoryName": "Mountain Bikes",
    "sellStartDate": "2024-01-01T00:00:00Z",
    "sellEndDate": null,
    "isAvailable": true,
    "isDiscontinued": false
  },
  "links": {
    "self": "/api/v1/products/1",
    "category": "/api/v1/categories/1",
    "subcategory": "/api/v1/categories/1/subcategories/1"
  }
}
```

**Error Response** (404 Not Found):
```json
{
  "success": false,
  "error": {
    "code": "PRODUCT_NOT_FOUND",
    "message": "Product with ID 999 was not found"
  }
}
```

---

### Create Product

**Endpoint**: `POST /api/v1/products`

**Authorization**: Required (Admin role)

**Request Body**:
```json
{
  "name": "New Mountain Bike",
  "productNumber": "MB-NEW-001",
  "color": "Blue",
  "listPrice": 3499.99,
  "standardCost": 2100.00,
  "size": "M",
  "weight": 27.5,
  "categoryId": 1,
  "subcategoryId": 1,
  "sellStartDate": "2024-03-01T00:00:00Z"
}
```

**Validation Rules**:
- `name`: Required, 1-50 characters
- `productNumber`: Required, unique, 1-25 characters
- `listPrice`: Required, >= 0
- `standardCost`: Required, >= 0
- `categoryId`: Required, must exist
- `sellStartDate`: Required

**Success Response** (201 Created):
```json
{
  "success": true,
  "data": {
    "productId": 501,
    "name": "New Mountain Bike",
    "productNumber": "MB-NEW-001",
    ...
  },
  "message": "Product created successfully",
  "links": {
    "self": "/api/v1/products/501"
  }
}
```

---

### Update Product

**Endpoint**: `PUT /api/v1/products/{id}`

**Authorization**: Required (Admin role)

**Request Body**: Same as Create Product

**Success Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "productId": 1,
    ...
  },
  "message": "Product updated successfully"
}
```

---

### Delete Product

**Endpoint**: `DELETE /api/v1/products/{id}`

**Authorization**: Required (Admin role)

**Success Response** (204 No Content):
- Empty response body

---

## Categories API

### Get All Categories

**Endpoint**: `GET /api/v1/categories`

**Example Request**:
```bash
GET /api/v1/categories
```

**Success Response** (200 OK):
```json
{
  "success": true,
  "data": [
    {
      "productCategoryId": 1,
      "name": "Bikes",
      "productCount": 125,
      "subcategories": [
        {
          "productSubcategoryId": 1,
          "name": "Mountain Bikes",
          "productCount": 45
        },
        {
          "productSubcategoryId": 2,
          "name": "Road Bikes",
          "productCount": 38
        }
      ]
    }
  ]
}
```

---

### Get Category by ID

**Endpoint**: `GET /api/v1/categories/{id}`

**Path Parameters**:
- `id` (int, required): Category ID

**Success Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "productCategoryId": 1,
    "name": "Bikes",
    "productCount": 125,
    "subcategories": [...]
  }
}
```

---

### Get Subcategories

**Endpoint**: `GET /api/v1/categories/{categoryId}/subcategories`

**Success Response** (200 OK):
```json
{
  "success": true,
  "data": [
    {
      "productSubcategoryId": 1,
      "productCategoryId": 1,
      "name": "Mountain Bikes",
      "productCount": 45
    }
  ]
}
```

---

## Health Checks

### Basic Health Check

**Endpoint**: `GET /health`

**Response**:
```json
{
  "status": "Healthy",
  "totalDuration": "00:00:00.0234567"
}
```

### Detailed Health Check

**Endpoint**: `GET /health/ready`

**Response**:
```json
{
  "status": "Healthy",
  "checks": {
    "database": {
      "status": "Healthy",
      "duration": "00:00:00.0156789"
    },
    "cache": {
      "status": "Healthy",
      "duration": "00:00:00.0023456"
    }
  }
}
```

---

## Pagination

### Standard Pagination

All list endpoints support pagination using these query parameters:

- `pageNumber` (default: 1): Page number to retrieve
- `pageSize` (default: 20, max: 100): Number of items per page

**Example**:
```
GET /api/v1/products?pageNumber=2&pageSize=50
```

### Pagination Response

```json
{
  "items": [...],
  "pageNumber": 2,
  "pageSize": 50,
  "totalCount": 150,
  "totalPages": 3,
  "hasNextPage": true,
  "hasPreviousPage": true
}
```

### HATEOAS Links

Navigation links are included in responses:

```json
{
  "links": {
    "self": "/api/v1/products?pageNumber=2&pageSize=50",
    "first": "/api/v1/products?pageNumber=1&pageSize=50",
    "prev": "/api/v1/products?pageNumber=1&pageSize=50",
    "next": "/api/v1/products?pageNumber=3&pageSize=50",
    "last": "/api/v1/products?pageNumber=3&pageSize=50"
  }
}
```

---

## Code Examples

### C# Client Example

```csharp
using System.Net.Http.Headers;

var client = new HttpClient
{
    BaseAddress = new Uri("https://localhost:5001")
};

// Set authentication
client.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", "your_token_here");

// Get products
var response = await client.GetAsync("/api/v1/products?pageSize=10");
var products = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<ProductDto>>>();

foreach (var product in products.Data.Items)
{
    Console.WriteLine($"{product.Name}: ${product.ListPrice}");
}
```

### JavaScript/Fetch Example

```javascript
const baseUrl = 'https://localhost:5001';
const token = 'your_token_here';

// Get products
const response = await fetch(`${baseUrl}/api/v1/products?pageSize=10`, {
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  }
});

const result = await response.json();
console.log('Products:', result.data.items);
```

### cURL Examples

```bash
# Get all products
curl -X GET "https://localhost:5001/api/v1/products" \
  -H "Authorization: Bearer your_token" \
  -H "Accept: application/json"

# Create product
curl -X POST "https://localhost:5001/api/v1/products" \
  -H "Authorization: Bearer your_token" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "New Product",
    "productNumber": "NP-001",
    "listPrice": 99.99,
    "standardCost": 60.00,
    "categoryId": 1,
    "subcategoryId": 1,
    "sellStartDate": "2024-03-01T00:00:00Z"
  }'
```

---

## Best Practices

1. **Use HTTPS**: Always use HTTPS in production
2. **Handle Rate Limits**: Implement exponential backoff
3. **Cache Responses**: Cache GET responses when appropriate
4. **Use ETags**: Leverage ETags for conditional requests
5. **Pagination**: Always paginate large result sets
6. **Error Handling**: Handle all error responses gracefully
7. **API Versioning**: Specify API version in requests

---

**Document Version**: 1.0
**Last Updated**: February 2026
**API Version**: 1.0
