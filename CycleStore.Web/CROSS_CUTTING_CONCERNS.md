# Cross-Cutting Concerns Implementation Guide

This document describes all enterprise-grade cross-cutting concerns implemented in the CycleStore API.

## Table of Contents
1. [Exception Handling](#exception-handling)
2. [Request/Response Logging](#requestresponse-logging)
3. [Performance Monitoring](#performance-monitoring)
4. [Authentication](#authentication)
5. [Authorization](#authorization)
6. [Health Checks](#health-checks)
7. [Rate Limiting](#rate-limiting)
8. [Caching](#caching)
9. [CORS](#cors)
10. [Audit Logging](#audit-logging)
11. [API Versioning](#api-versioning)

---

## Exception Handling

### RFC 7807 ProblemDetails
All exceptions are transformed into RFC 7807-compliant ProblemDetails responses.

**Middleware:** `ExceptionHandlingMiddleware`

**Features:**
- Returns standardized problem details for all exceptions
- Includes correlation ID for tracing
- Environment-aware (shows stack trace in development)
- Custom handling for validation, not found, unauthorized, and invalid operation exceptions

**Response Format:**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.6.1",
  "title": "Internal Server Error",
  "status": 500,
  "instance": "/api/products/123",
  "detail": "An error occurred while processing your request.",
  "correlationId": "abc-123-def-456",
  "timestamp": "2024-01-15T10:30:00Z"
}
```

---

## Request/Response Logging

### Correlation ID Tracking
Every request is assigned a unique correlation ID for distributed tracing.

**Middleware:** `RequestLoggingMiddleware`

**Features:**
- Generates or accepts correlation IDs from upstream services
- Adds correlation ID to response headers (`X-Correlation-ID`)
- Enriches all logs with correlation ID using Serilog LogContext
- Logs request start, completion, and failures
- Includes timing information, status codes, and client details

**Response Headers:**
```
X-Correlation-ID: 550e8400-e29b-41d4-a716-446655440000
X-Response-Time-Ms: 45
```

---

## Performance Monitoring

### Slow Request Detection
Automatically identifies and logs slow endpoints.

**Middleware:** `PerformanceMonitoringMiddleware`

**Features:**
- Configurable threshold (default: 1000ms)
- Logs warnings for slow requests
- Adds performance metrics to response headers
- Includes correlation ID, user agent, and detailed timing

**Configuration:**
```json
{
  "Performance": {
    "SlowRequestThresholdMs": 1000
  }
}
```

---

## Authentication

### JWT Bearer Authentication
Secure token-based authentication using JWT.

**Configuration:** `AuthenticationConfiguration`

**Features:**
- Token validation with signature verification
- Issuer and audience validation
- Token expiration with configurable clock skew
- Automatic token refresh support
- Custom event handlers for authentication failures

**Configuration:**
```json
{
  "JwtSettings": {
    "SecretKey": "your-secret-key-here",
    "Issuer": "CycleStore.Api",
    "Audience": "CycleStore.Client",
    "ExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
```

**Usage in Controllers:**
```csharp
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // Protected endpoint
}
```

---

## Authorization

### Policy-Based Authorization
Comprehensive role-based and claims-based access control.

**Configuration:** `AuthorizationConfiguration`

**Available Policies:**

#### Role-Based Policies
- `RequireAdministratorRole`
- `RequireManagerRole`
- `RequireEmployeeRole`
- `RequireCustomerRole`

#### Claims-Based Policies
- `CanManageProducts`
- `CanViewProducts`
- `CanManageCategories`
- `CanViewCategories`
- `CanManageOrders`
- `CanViewOrders`
- `CanManageCustomers`
- `CanViewCustomers`

#### Combination Policies
- `CanDeleteProducts` (requires role + claim)
- `CanProcessRefunds` (requires role + claim)

#### Custom Requirement Policies
- `MustBeVerifiedUser`
- `MinimumAge18`
- `ApiAccess`

**Usage in Controllers:**
```csharp
[Authorize(Policy = "CanManageProducts")]
[HttpPost]
public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
{
    // Only users with Products.Manage permission can access
}
```

---

## Health Checks

### Comprehensive Health Monitoring
Multiple health check endpoints for different purposes.

**Configuration:** `HealthChecksConfiguration`

**Endpoints:**
- `/health` - Complete health check (all checks)
- `/health/live` - Liveness probe (basic application health)
- `/health/ready` - Readiness probe (includes database connectivity)
- `/health-ui` - Health checks dashboard UI

**Included Checks:**
1. **Database** - SQL Server connectivity and DbContext
2. **Memory** - Application memory usage
3. **Disk** - Available disk space
4. **Redis** - Cache connectivity (if configured)
5. **Application** - Custom application health

**Response Format:**
```json
{
  "status": "Healthy",
  "totalDuration": "00:00:00.0234567",
  "entries": {
    "database": {
      "status": "Healthy",
      "duration": "00:00:00.0123456"
    },
    "memory": {
      "status": "Healthy",
      "data": {
        "message": "Memory usage: 256 MB"
      }
    }
  }
}
```

---

## Rate Limiting

### API Abuse Prevention
Multiple rate limiting strategies to protect endpoints.

**Configuration:** `RateLimitingConfiguration`

**Policies:**
1. **Global** - 1000 requests per minute per IP
2. **Api** - 100 requests per minute per IP
3. **Auth** - 5 requests per 15 minutes per IP (strict)
4. **Sliding** - 50 requests per 30-second sliding window
5. **TokenBucket** - Token bucket algorithm for smooth rate limiting

**Configuration:**
```json
{
  "RateLimiting": {
    "Global": {
      "PermitLimit": 1000,
      "WindowMinutes": 1
    },
    "Api": {
      "PermitLimit": 100,
      "WindowMinutes": 1
    },
    "Auth": {
      "PermitLimit": 5,
      "WindowMinutes": 15
    }
  }
}
```

**Usage:**
```csharp
[EnableRateLimiting("Auth")]
[HttpPost("login")]
public async Task<IActionResult> Login([FromBody] LoginRequest request)
{
    // Strict rate limiting for authentication endpoints
}
```

**Response (when rate limit exceeded):**
```json
{
  "type": "https://tools.ietf.org/html/rfc6585#section-4",
  "title": "Too Many Requests",
  "status": 429,
  "detail": "Rate limit exceeded. Please retry after 60 seconds.",
  "instance": "/api/auth/login"
}
```

**Response Headers:**
```
Retry-After: 60
```

---

## Caching

### Multi-Layer Caching Strategy
Response caching, output caching, and distributed caching with Redis.

**Configuration:** `CachingConfiguration`

**Caching Layers:**

#### 1. Response Caching
HTTP-level caching for static content.

**Configuration:**
```json
{
  "Caching": {
    "Response": {
      "MaximumBodySize": 1048576,
      "SizeLimit": 104857600
    }
  }
}
```

#### 2. Output Caching
ASP.NET Core output caching for dynamic content.

**Policies:**
- `Products` - 10 minutes
- `Categories` - 30 minutes
- `Static` - 24 hours

**Usage:**
```csharp
[OutputCache(PolicyName = "Products")]
[HttpGet]
public async Task<IActionResult> GetProducts()
{
    // Response cached for 10 minutes
}
```

#### 3. Distributed Caching (Redis)
Shared cache across multiple application instances.

**Configuration:**
```json
{
  "ConnectionStrings": {
    "Redis": "localhost:6379"
  },
  "Caching": {
    "Redis": {
      "InstanceName": "CycleStore:",
      "ConnectTimeoutMs": 5000,
      "SyncTimeoutMs": 5000
    }
  }
}
```

**Usage:**
```csharp
public class ProductService
{
    private readonly IDistributedCache _cache;

    public async Task<Product> GetProductAsync(int id)
    {
        var cacheKey = $"product:{id}";
        var cached = await _cache.GetStringAsync(cacheKey);

        if (cached != null)
            return JsonSerializer.Deserialize<Product>(cached);

        var product = await _repository.GetByIdAsync(id);
        await _cache.SetStringAsync(cacheKey,
            JsonSerializer.Serialize(product),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            });

        return product;
    }
}
```

---

## CORS

### Environment-Specific CORS Policies
Cross-Origin Resource Sharing with strict production policies.

**Configuration:** `CorsConfiguration`

**Policies:**

#### Development Policy
- Allows all origins, methods, and headers
- Exposes custom headers for debugging

#### Production Policy
- Strict allowed origins from configuration
- Limited HTTP methods
- Credential support
- Preflight caching

#### API Clients Policy
- For trusted API consumers
- Includes rate limiting headers

#### Public API Policy
- For public endpoints (no credentials)
- Read-only access

#### Mobile App Policy
- For Capacitor/Ionic mobile apps
- Special origin handling

**Configuration:**
```json
{
  "Cors": {
    "AllowedOrigins": [
      "https://app.example.com",
      "https://admin.example.com"
    ],
    "ApiAllowedOrigins": [
      "https://api-client.example.com"
    ],
    "MobileAllowedOrigins": [
      "capacitor://localhost",
      "ionic://localhost"
    ]
  }
}
```

---

## Audit Logging

### Sensitive Operation Tracking
Detailed logging for all CREATE, UPDATE, DELETE operations on sensitive endpoints.

**Middleware:** `AuditLoggingMiddleware`

**Features:**
- Tracks all modifying operations (POST, PUT, DELETE, PATCH)
- Captures user identity, IP address, and request details
- Logs request body for small payloads (<10KB)
- Includes correlation ID for tracing
- Duration and status code tracking

**Configuration:**
```json
{
  "AuditLogging": {
    "Enabled": true,
    "SensitiveEndpoints": [
      "/api/products",
      "/api/categories",
      "/api/orders",
      "/api/customers",
      "/api/users"
    ]
  }
}
```

**Log Format:**
```
[INFO] AUDIT: POST /api/products by john.doe (john.doe@example.com) from 192.168.1.1
- Status: 201, Duration: 123ms, RequestId: abc-123-def-456
```

**Production Recommendations:**
- Send audit logs to separate storage (Azure Event Hub, AWS CloudTrail)
- Implement log retention policies
- Set up alerts for suspicious patterns

---

## API Versioning

### URL-Based Versioning
Flexible API versioning with multiple strategies.

**Configuration:** `ApiVersioningConfiguration`

**Versioning Methods:**
1. **URL Segment** (default): `/api/v1/products`
2. **Header**: `X-API-Version: 1.0`
3. **Query String**: `/api/products?api-version=1.0`
4. **Media Type**: `Accept: application/json;v=1.0`

**Configuration:**
```json
{
  "ApiVersioning": {
    "Method": "UrlSegment"
  }
}
```

**Usage in Controllers:**
```csharp
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class ProductsV1Controller : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        // Version 1.0 implementation
    }
}

[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class ProductsV2Controller : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        // Version 2.0 implementation with breaking changes
    }
}
```

**Deprecation:**
```csharp
[ApiVersion("1.0", Deprecated = true)]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController : ControllerBase
{
    // Version 1.0 is deprecated, version 2.0 is current
}
```

**Response Headers:**
```
api-supported-versions: 1.0, 2.0
api-deprecated-versions: 1.0
```

---

## Middleware Pipeline Order

The middleware execution order is critical for proper functionality:

1. **RequestLoggingMiddleware** - First to capture all requests
2. **PerformanceMonitoringMiddleware** - Early to measure total time
3. **ExceptionHandlingMiddleware** - Catch any unhandled exceptions
4. **HTTPS Redirection**
5. **Static Files**
6. **Routing**
7. **CORS** - Must be after routing and before authentication
8. **Rate Limiting** - Before authentication to protect auth endpoints
9. **Authentication** - Must be before authorization
10. **Authorization**
11. **AuditLoggingMiddleware** - After authentication for user context
12. **Response Caching**
13. **Output Caching**

---

## Testing Cross-Cutting Concerns

### Health Checks
```bash
curl http://localhost:5000/health
curl http://localhost:5000/health/live
curl http://localhost:5000/health/ready
```

### Authentication
```bash
# Get token
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"password"}'

# Use token
curl http://localhost:5000/api/products \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Rate Limiting
```bash
# Test rate limiting
for i in {1..10}; do
  curl http://localhost:5000/api/products
done
```

### Correlation ID
```bash
# Provide correlation ID
curl http://localhost:5000/api/products \
  -H "X-Correlation-ID: my-custom-correlation-id"
```

### API Versioning
```bash
# Version 1
curl http://localhost:5000/api/v1/products

# Version 2
curl http://localhost:5000/api/v2/products
```

---

## Security Considerations

1. **JWT Secret Key**: Change the secret key in production and store it securely (Key Vault, Secrets Manager)
2. **CORS Origins**: Configure allowed origins strictly for production
3. **Rate Limiting**: Adjust limits based on your application's needs
4. **Audit Logs**: Store in separate secure location with retention policies
5. **HTTPS**: Always enforce HTTPS in production
6. **Sensitive Data**: Never log sensitive data (passwords, credit cards, etc.)

---

## Monitoring & Observability

### Recommended Tools
- **Application Insights** / **AWS CloudWatch** - Application monitoring
- **Serilog Sinks** - Send logs to centralized logging (Seq, ELK, Splunk)
- **Health Checks UI** - Built-in dashboard at `/health-ui`
- **Redis Insights** - Monitor cache performance

### Key Metrics to Monitor
- Request duration (p50, p95, p99)
- Error rate by endpoint
- Rate limiting rejections
- Cache hit ratio
- Health check status
- Authentication failures
- Slow request frequency

---

## Production Deployment Checklist

- [ ] Update JWT secret key
- [ ] Configure production CORS origins
- [ ] Set up Redis for distributed caching
- [ ] Configure production database connection
- [ ] Review and adjust rate limiting thresholds
- [ ] Set up external audit log storage
- [ ] Configure Application Insights / CloudWatch
- [ ] Test health check endpoints with orchestrator (Kubernetes)
- [ ] Set up alerts for health check failures
- [ ] Configure log retention policies
- [ ] Enable HTTPS and HSTS
- [ ] Review and test authorization policies
- [ ] Set up automated backups for audit logs

---

## Troubleshooting

### Issue: Rate Limiting Too Aggressive
**Solution:** Adjust `PermitLimit` and `WindowMinutes` in appsettings.json

### Issue: Redis Connection Failures
**Solution:** Middleware falls back to in-memory cache automatically. Check Redis connection string.

### Issue: JWT Token Invalid
**Solution:** Verify SecretKey, Issuer, and Audience match between token generation and validation

### Issue: CORS Errors
**Solution:** Add your origin to `AllowedOrigins` in appsettings.json

### Issue: Health Checks Failing
**Solution:** Check individual health check logs for specific failures (database, Redis, etc.)

---

## Additional Resources

- [RFC 7807 - Problem Details](https://tools.ietf.org/html/rfc7807)
- [ASP.NET Core Rate Limiting](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit)
- [JWT Best Practices](https://tools.ietf.org/html/rfc8725)
- [Health Checks in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks)
- [API Versioning Best Practices](https://learn.microsoft.com/en-us/aspnet/core/web-api/versioning)
