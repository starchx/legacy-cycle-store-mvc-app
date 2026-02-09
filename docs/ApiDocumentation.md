# API Documentation

## AdventureWorks API Endpoints

Base URL: `https://localhost:5001` (Development)

All endpoints return JSON responses.

## Product Categories

### Get All Product Categories

```http
GET /api/product-categories
```

**Response:** 200 OK
```json
[
  {
    "id": 1,
    "name": "Bikes",
    "rowGuid": "cfbda25c-df71-47a7-b81b-64ee161aa37c",
    "modifiedDate": "2024-01-01T00:00:00Z"
  }
]
```

### Get Product Category by Name

```http
GET /api/product-categories/{name}
```

**Parameters:**
- `name` (string, required): Category name

**Response:** 200 OK / 404 Not Found
```json
{
  "id": 1,
  "name": "Bikes",
  "rowGuid": "cfbda25c-df71-47a7-b81b-64ee161aa37c",
  "modifiedDate": "2024-01-01T00:00:00Z"
}
```

**Validation:**
- Name is required
- Name must not exceed 50 characters

## Products

### Get Product by ID

```http
GET /api/products/{id}
```

**Parameters:**
- `id` (integer, required): Product ID

**Response:** 200 OK / 404 Not Found
```json
{
  "id": 1,
  "name": "Mountain-100 Silver",
  "productNumber": "BK-M18S-42",
  "makeFlag": true,
  "finishedGoodsFlag": true,
  "color": "Silver",
  "safetyStockLevel": 100,
  "reorderPoint": 75,
  "standardCost": 1912.15,
  "listPrice": 3399.99,
  "size": "42",
  "weight": 20.5,
  "productSubcategoryID": 1,
  "sellStartDate": "2024-01-01T00:00:00Z",
  "rowGuid": "...",
  "modifiedDate": "2024-01-01T00:00:00Z"
}
```

### Get Product by Name

```http
GET /api/products/by-name/{name}
```

**Parameters:**
- `name` (string, required): Product name

**Response:** 200 OK / 404 Not Found

**Validation:**
- Name is required
- Name must not exceed 50 characters

### Get Products by Category

```http
GET /api/products/by-category/{categoryId}
```

**Parameters:**
- `categoryId` (integer, required): Category ID

**Response:** 200 OK
```json
[
  {
    "id": 1,
    "name": "Mountain-100 Silver",
    "productNumber": "BK-M18S-42",
    "color": "Silver",
    "standardCost": 1912.15,
    "listPrice": 3399.99,
    "size": "42",
    "weight": 20.5,
    "productSubcategoryID": 1,
    "sellStartDate": "2024-01-01T00:00:00Z",
    "modifiedDate": "2024-01-01T00:00:00Z"
  }
]
```

### Get Product Colors

```http
GET /api/products/colors
```

**Response:** 200 OK
```json
[
  "Black",
  "Blue",
  "Red",
  "Silver",
  "Yellow"
]
```

**Description:** Returns distinct list of all product colors, sorted alphabetically.

## Health Check

### System Health

```http
GET /health
```

**Response:** 200 OK / 503 Service Unavailable
```json
{
  "status": "Healthy",
  "checks": [
    {
      "name": "database",
      "status": "Healthy"
    }
  ]
}
```

## Error Responses

All error responses follow RFC 7807 Problem Details format:

### Validation Error (400)

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred",
  "status": 400,
  "errors": {
    "Name": ["Product name is required"],
    "Price": ["Price must be greater than 0"]
  }
}
```

### Not Found (404)

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "The specified resource was not found",
  "status": 404
}
```

### Server Error (500)

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.6.1",
  "title": "An error occurred while processing your request",
  "status": 500
}
```

## Using the API

### Using cURL

```bash
# Get all categories
curl -X GET https://localhost:5001/api/product-categories

# Get category by name
curl -X GET https://localhost:5001/api/product-categories/Bikes

# Get product by ID
curl -X GET https://localhost:5001/api/products/1

# Get products by category
curl -X GET https://localhost:5001/api/products/by-category/1
```

### Using C# HttpClient

```csharp
using var client = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };

// Get all categories
var categories = await client.GetFromJsonAsync<List<ProductCategoryDto>>("/api/product-categories");

// Get product by ID
var product = await client.GetFromJsonAsync<ProductDetailDto>("/api/products/1");
```

### Using JavaScript/Fetch

```javascript
// Get all categories
const response = await fetch('https://localhost:5001/api/product-categories');
const categories = await response.json();

// Get product by name
const product = await fetch('https://localhost:5001/api/products/by-name/Mountain-100');
const data = await product.json();
```

## Authentication & Authorization

Currently, the API does not require authentication. When authentication is added:

- Endpoints will require `Authorization: Bearer {token}` header
- 401 Unauthorized returned for missing/invalid tokens
- 403 Forbidden returned for insufficient permissions

## Rate Limiting

No rate limiting is currently implemented. Consider adding for production deployments.

## Swagger/OpenAPI

Interactive API documentation available at:
- **Development**: https://localhost:5001/swagger
- **Specification**: https://localhost:5001/swagger/v1/swagger.json

## Versioning

API versioning is not currently implemented. When added, URLs will include version:
- `GET /api/v1/products`
- `GET /api/v2/products`

## Support

For issues or questions, please refer to:
- [Architecture Documentation](Architecture.md)
- [Developer Guide](DeveloperGuide.md)
- [Testing Strategy](TestingStrategy.md)
