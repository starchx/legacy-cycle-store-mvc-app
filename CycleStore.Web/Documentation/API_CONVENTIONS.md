# CycleStore API Conventions

## Overview

This document describes the conventions and standards used in the CycleStore API. Following these conventions ensures consistency and predictability across all API endpoints.

## Base URL

### Development
```
https://localhost:5001/api/v1
```

### Production
```
https://api.cyclestore.com/api/v1
```

## API Versioning

### URL Path Versioning (Default)
The API uses URL path versioning as the primary versioning strategy:

```
GET /api/v1/products
GET /api/v2/products
```

### Alternative Versioning Methods
The API also supports (if configured):

**Header-based versioning:**
```
GET /api/products
X-API-Version: 1.0
```

**Query string versioning:**
```
GET /api/products?api-version=1.0
```

### Version Lifecycle
- **v1.0**: Current stable version
- Deprecated versions will be supported for 12 months after deprecation announcement
- Breaking changes will result in a new major version

## HTTP Methods

The API follows REST conventions for HTTP methods:

| Method | Purpose | Idempotent | Safe |
|--------|---------|------------|------|
| GET | Retrieve resources | ✅ | ✅ |
| POST | Create new resources | ❌ | ❌ |
| PUT | Update existing resources (full update) | ✅ | ❌ |
| PATCH | Partial update of resources | ❌ | ❌ |
| DELETE | Remove resources | ✅ | ❌ |

## Request/Response Format

### Content Type
- **Request**: `application/json`
- **Response**: `application/json`

### Standard Response Wrapper

All successful responses follow this structure:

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

### Error Response Format

All error responses follow this structure:

```json
{
  "success": false,
  "message": "Error message",
  "detail": "Detailed error description",
  "statusCode": 400,
  "errorCode": "ERROR_CODE",
  "timestamp": "2024-02-16T10:30:00Z",
  "correlationId": "550e8400-e29b-41d4-a716-446655440000",
  "path": "/api/v1/products/123"
}
```

### Validation Error Response

Validation errors include field-specific messages:

```json
{
  "success": false,
  "message": "One or more validation errors occurred",
  "statusCode": 400,
  "errorCode": "VALIDATION_ERROR",
  "timestamp": "2024-02-16T10:30:00Z",
  "correlationId": "550e8400-e29b-41d4-a716-446655440000",
  "path": "/api/v1/products",
  "errors": {
    "Name": ["Product name is required", "Product name must be at least 3 characters"],
    "Price": ["Price must be greater than 0"]
  },
  "errorCount": 3
}
```

## HTTP Status Codes

The API uses standard HTTP status codes:

### Success Codes (2xx)
- **200 OK**: Request succeeded
- **201 Created**: Resource created successfully
- **204 No Content**: Request succeeded with no response body

### Client Error Codes (4xx)
- **400 Bad Request**: Invalid request data or validation error
- **401 Unauthorized**: Authentication required or failed
- **403 Forbidden**: Insufficient permissions
- **404 Not Found**: Resource does not exist
- **409 Conflict**: Resource conflict (e.g., duplicate name)
- **429 Too Many Requests**: Rate limit exceeded

### Server Error Codes (5xx)
- **500 Internal Server Error**: Unexpected server error
- **503 Service Unavailable**: Service temporarily unavailable

## Pagination

### Query Parameters

```
GET /api/v1/products?pageNumber=1&pageSize=10
```

| Parameter | Type | Default | Min | Max | Description |
|-----------|------|---------|-----|-----|-------------|
| pageNumber | integer | 1 | 1 | - | Page number (1-based) |
| pageSize | integer | 10 | 1 | 100 | Items per page |

### Paginated Response

```json
{
  "success": true,
  "data": [ /* array of items */ ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 100,
  "totalPages": 10,
  "hasNextPage": true,
  "hasPreviousPage": false,
  "firstPageUrl": "/api/v1/products?pageNumber=1&pageSize=10",
  "lastPageUrl": "/api/v1/products?pageNumber=10&pageSize=10",
  "nextPageUrl": "/api/v1/products?pageNumber=2&pageSize=10",
  "previousPageUrl": null
}
```

## Sorting

### Query Parameters

```
GET /api/v1/products?sortBy=Name&sortOrder=asc
```

| Parameter | Type | Default | Values | Description |
|-----------|------|---------|--------|-------------|
| sortBy | string | - | Field name | Field to sort by |
| sortOrder | string | asc | asc, desc | Sort direction |

### Sortable Fields

**Products:**
- Name
- Price (ListPrice)
- Category
- CreatedDate
- ModifiedDate

**Categories:**
- Name
- ProductCount

## Filtering

### Query Parameters

```
GET /api/v1/products?search=mountain&category=Bikes&minPrice=100&maxPrice=1000
```

| Parameter | Type | Description |
|-----------|------|-------------|
| search | string | Search term (searches name and description) |
| category | string | Filter by category name |
| minPrice | decimal | Minimum price filter |
| maxPrice | decimal | Maximum price filter |

### Filter Logic
- Multiple filters are combined with AND logic
- Search is case-insensitive and matches partial text
- Price filters are inclusive (>= minPrice, <= maxPrice)

## Authentication

### JWT Bearer Token

Protected endpoints require a JWT Bearer token in the Authorization header:

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Token Acquisition

Get a token from the authentication endpoint:

```
POST /api/v1/auth/login
Content-Type: application/json

{
  "username": "user@example.com",
  "password": "password123"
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

### Token Expiration
- Access tokens expire after 1 hour
- Refresh tokens expire after 30 days
- Use the refresh token to obtain a new access token without re-authentication

## Rate Limiting

### Default Limits

| Limit Type | Limit | Window |
|------------|-------|--------|
| Per IP | 100 requests | 1 minute |
| Per User (Authenticated) | 1000 requests | 1 hour |
| Per Endpoint (High-cost) | 10 requests | 1 minute |

### Rate Limit Headers

Responses include rate limit information:

```
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 95
X-RateLimit-Reset: 2024-02-16T10:31:00Z
```

### Rate Limit Exceeded Response

```json
{
  "success": false,
  "message": "Rate limit exceeded",
  "statusCode": 429,
  "errorCode": "RATE_LIMIT_EXCEEDED",
  "detail": "You have exceeded the rate limit. Please try again later.",
  "timestamp": "2024-02-16T10:30:00Z",
  "metadata": {
    "retryAfter": 30,
    "limit": 100,
    "window": "1 minute"
  }
}
```

## HATEOAS (Hypermedia)

### Resource Links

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
    "category": "/api/v1/categories/1",
    "all-products": "/api/v1/products"
  }
}
```

### Link Relations

| Relation | Description |
|----------|-------------|
| self | Current resource |
| update | Update endpoint for this resource |
| delete | Delete endpoint for this resource |
| related | Related resources |
| next | Next page (pagination) |
| previous | Previous page (pagination) |

## Correlation IDs

Every request is assigned a correlation ID for tracking:

### Request Header (Optional)
```
X-Correlation-ID: 550e8400-e29b-41d4-a716-446655440000
```

If not provided, the server generates one automatically.

### Response Header
```
X-Correlation-ID: 550e8400-e29b-41d4-a716-446655440000
```

Use this ID when reporting issues or contacting support.

## Caching

### Cache Headers

Responses include appropriate cache headers:

```
Cache-Control: public, max-age=300
ETag: "33a64df551425fcc55e4d42a148795d9f25f89d4"
Last-Modified: Thu, 16 Feb 2024 10:00:00 GMT
```

### Conditional Requests

Use ETags for conditional requests:

```
GET /api/v1/products/717
If-None-Match: "33a64df551425fcc55e4d42a148795d9f25f89d4"
```

Response: `304 Not Modified` if resource hasn't changed.

## Field Naming Conventions

- **PascalCase** for JSON property names (consistent with C# conventions)
- **camelCase** for query parameters
- Date/time fields use **ISO 8601** format: `2024-02-16T10:30:00Z`
- Currency fields are **decimal** values (e.g., `2499.99`)
- Boolean fields use `true`/`false` (not 1/0)

## Deprecation Policy

### Deprecation Announcement
- Deprecated features will be announced 6 months in advance
- Deprecation notices appear in:
  - API documentation
  - Response headers: `Deprecation: true`
  - Swagger/OpenAPI spec

### Deprecation Header
```
Deprecation: Sat, 16 Aug 2024 00:00:00 GMT
Link: </api/v2/products>; rel="successor-version"
```

### Support Timeline
- Deprecated features remain functional for 12 months
- Critical security issues may force earlier removal

## Best Practices

### General Guidelines
1. Always specify API version in requests
2. Include correlation IDs for tracking
3. Implement retry logic with exponential backoff
4. Handle rate limits gracefully
5. Use pagination for large datasets
6. Cache responses when appropriate
7. Validate input before sending requests
8. Log correlation IDs for debugging

### Error Handling
1. Check `success` field before processing data
2. Display user-friendly messages from `message` field
3. Log `detail` and `correlationId` for debugging
4. Handle specific HTTP status codes appropriately
5. Implement circuit breaker patterns for resilience

### Performance Tips
1. Use filtering to reduce response size
2. Implement client-side caching with ETags
3. Request only needed fields (future: field selection)
4. Use pagination with reasonable page sizes
5. Compress requests/responses (gzip)

## Support

For API support, contact:
- Email: api-support@cyclestore.com
- Documentation: https://api.cyclestore.com/docs
- Status Page: https://status.cyclestore.com

Include correlation IDs when reporting issues.
