# Logging, Monitoring, and Observability

## Overview

CycleStore implements comprehensive logging, monitoring, and observability using **Serilog**, **Application Insights**, and structured logging patterns. This document describes the logging conventions, configuration, and best practices.

## Table of Contents

1. [Architecture](#architecture)
2. [Logging Levels](#logging-levels)
3. [Structured Logging](#structured-logging)
4. [Correlation IDs](#correlation-ids)
5. [Logging Sinks](#logging-sinks)
6. [Sensitive Data Masking](#sensitive-data-masking)
7. [Business Metrics](#business-metrics)
8. [Performance Monitoring](#performance-monitoring)
9. [Audit Logging](#audit-logging)
10. [Configuration](#configuration)
11. [Best Practices](#best-practices)

---

## Architecture

### Logging Layers

```
┌─────────────────────────────────────────────────────────────┐
│                     Web Layer (Presentation)                 │
│  - RequestLoggingMiddleware (HTTP request/response)         │
│  - ExceptionHandlingMiddleware (Global error handling)       │
│  - AuditLoggingMiddleware (Sensitive operations)             │
│  - PerformanceMonitoringMiddleware (Performance tracking)    │
└─────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────┐
│                  Application Layer (Use Cases)               │
│  - LoggingBehaviour (MediatR request/response logging)       │
│  - ValidationBehaviour (Validation errors)                   │
│  - PerformanceBehaviour (Slow query detection)               │
└─────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────┐
│               Infrastructure Layer (Data Access)             │
│  - MetricsService (Custom business metrics)                  │
│  - BusinessMetricsService (Business KPI tracking)            │
│  - EF Core logging (Database queries)                        │
└─────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────┐
│                      Serilog Sinks                           │
│  - Console (Development)                                     │
│  - File (All environments)                                   │
│  - Seq (Structured log analysis)                             │
│  - Application Insights (Production APM)                     │
│  - Elasticsearch (Log aggregation - optional)                │
└─────────────────────────────────────────────────────────────┘
```

---

## Logging Levels

### Level Guidelines

| Level       | When to Use                                      | Retention (Prod) |
|-------------|--------------------------------------------------|------------------|
| **Trace**   | Very detailed diagnostics (rarely used)          | Not logged       |
| **Debug**   | Development debugging, detailed flow information | Not logged       |
| **Information** | Normal application flow, business events     | 90 days          |
| **Warning** | Unusual but not error situations                 | 90 days          |
| **Error**   | Errors and exceptions that require attention     | 365 days         |
| **Critical**| Critical failures requiring immediate action     | 365 days         |

### Environment-Specific Levels

**Development:**
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug",
      "Override": {
        "Microsoft": "Information",
        "Microsoft.EntityFrameworkCore": "Debug",
        "CycleStore": "Debug"
      }
    }
  }
}
```

**Production:**
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.EntityFrameworkCore": "Warning",
        "CycleStore": "Information"
      }
    }
  }
}
```

---

## Structured Logging

### Schema

All log entries follow a consistent structured format:

```json
{
  "Timestamp": "2024-02-16T10:30:45.123Z",
  "Level": "Information",
  "MessageTemplate": "HTTP {Method} {Path} completed with status {StatusCode} in {ElapsedMilliseconds}ms",
  "Properties": {
    "Method": "GET",
    "Path": "/api/products/123",
    "StatusCode": 200,
    "ElapsedMilliseconds": 145,
    "CorrelationId": "abc123-def456-ghi789",
    "MachineName": "web-server-01",
    "ThreadId": 12,
    "ProcessId": 4567,
    "SourceContext": "CycleStore.Web.Middleware.RequestLoggingMiddleware",
    "Application": "CycleStore",
    "Environment": "Production"
  },
  "Exception": null
}
```

### Message Template Conventions

**✅ Good - Structured:**
```csharp
_logger.LogInformation(
    "Order {OrderId} created by customer {CustomerId} with total {Total:C}",
    orderId,
    customerId,
    total);
```

**❌ Bad - String Interpolation:**
```csharp
_logger.LogInformation($"Order {orderId} created by customer {customerId}");
```

### Property Naming Conventions

- Use **PascalCase** for property names
- Use semantic names (e.g., `OrderId`, not `id`)
- Include units where applicable (e.g., `ElapsedMilliseconds`, `AmountUSD`)

---

## Correlation IDs

### Purpose

Correlation IDs enable distributed tracing across multiple services and requests.

### Implementation

**Request Logging Middleware:**
```csharp
// Generate or retrieve correlation ID
var correlationId = GetOrCreateCorrelationId(context);

// Add to HttpContext for downstream use
context.Items["CorrelationId"] = correlationId;

// Add to response headers for client tracking
context.Response.Headers["X-Correlation-ID"] = correlationId;

// Enrich all logs with correlation ID
using (LogContext.PushProperty("CorrelationId", correlationId))
{
    // All logs within this scope include the correlation ID
    await _next(context);
}
```

### Usage in Application Code

```csharp
// Correlation ID is automatically included from LogContext
_logger.LogInformation("Processing order {OrderId}", orderId);
```

### Tracking Requests

**Client sends correlation ID:**
```http
GET /api/products/123 HTTP/1.1
X-Correlation-ID: abc123-def456-ghi789
```

**Server includes in response:**
```http
HTTP/1.1 200 OK
X-Correlation-ID: abc123-def456-ghi789
```

All logs for this request will include `CorrelationId: abc123-def456-ghi789`.

---

## Logging Sinks

### 1. Console Sink

**Purpose:** Development debugging and container logs

**Configuration:**
```json
{
  "Name": "Console",
  "Args": {
    "theme": "Serilog.Sinks.SystemConsole.Themes.AnsiConsoleTheme::Code, Serilog.Sinks.Console",
    "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
    "restrictedToMinimumLevel": "Information"
  }
}
```

### 2. File Sink

**Purpose:** Persistent logs on disk

**Files:**
- `logs/cyclestore-.log` - All logs (Information+)
- `logs/cyclestore-errors-.log` - Errors only (Warning+)

**Configuration:**
```json
{
  "Name": "File",
  "Args": {
    "path": "logs/cyclestore-.log",
    "rollingInterval": "Day",
    "retainedFileCountLimit": 90,
    "fileSizeLimitBytes": 104857600,
    "rollOnFileSizeLimit": true,
    "outputTemplate": "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{Level}] [CorrelationId: {CorrelationId}] {Message}{NewLine}{Exception}"
  }
}
```

**Retention Policy:**
- Regular logs: 90 days
- Error logs: 365 days

### 3. Seq Sink

**Purpose:** Structured log analysis and querying

**URL:** http://localhost:5341 (Development)

**Features:**
- Full-text search
- Structured property filtering
- Real-time log streaming
- Alerting and dashboards

**Configuration:**
```json
{
  "Name": "Seq",
  "Args": {
    "serverUrl": "http://localhost:5341",
    "apiKey": "",
    "restrictedToMinimumLevel": "Information"
  }
}
```

**Example Queries:**
```
CorrelationId = 'abc123'
StatusCode >= 400
ElapsedMilliseconds > 1000
@Exception is not null
```

### 4. Application Insights

**Purpose:** Production APM and monitoring

**Features:**
- Real-time performance monitoring
- Dependency tracking (SQL, HTTP, Redis)
- Exception tracking with stack traces
- Custom metrics and events
- Application map and distributed tracing

**Configuration:**
```json
{
  "ApplicationInsights": {
    "ConnectionString": "InstrumentationKey=...;IngestionEndpoint=https://...",
    "EnableAdaptiveSampling": true,
    "EnableDependencyTrackingTelemetryModule": true
  }
}
```

### 5. Elasticsearch (Optional)

**Purpose:** Log aggregation for large-scale deployments

**Configuration:**
```json
{
  "Name": "Elasticsearch",
  "Args": {
    "nodeUris": "http://elasticsearch:9200",
    "indexFormat": "cyclestore-logs-{0:yyyy.MM}",
    "autoRegisterTemplate": true
  }
}
```

**Visualize with Kibana:**
- Dashboard: http://localhost:5601

---

## Sensitive Data Masking

### Sensitive Fields

The following data is **NEVER** logged:

- Passwords
- Credit card numbers
- Social Security Numbers
- API keys and tokens
- Connection strings with credentials

### Implementation

**Request Body Logging:**
```csharp
// Only log request bodies < 10KB and mask sensitive fields
if (context.Request.ContentLength < 10240)
{
    var requestBody = await ReadRequestBodyAsync(context);
    var sanitizedBody = MaskSensitiveData(requestBody);
    auditInfo.RequestBody = sanitizedBody;
}
```

**Masking Function:**
```csharp
private string MaskSensitiveData(string data)
{
    var sensitiveFields = new[] { "password", "creditCard", "ssn", "token" };

    foreach (var field in sensitiveFields)
    {
        data = Regex.Replace(
            data,
            $"\"{field}\"\\s*:\\s*\"[^\"]*\"",
            $"\"{field}\": \"***REDACTED***\"",
            RegexOptions.IgnoreCase);
    }

    return data;
}
```

---

## Business Metrics

### Custom Metrics Service

**Interface:**
```csharp
public interface IMetricsService
{
    void IncrementCounter(string metricName, Dictionary<string, string>? tags = null);
    void RecordGauge(string metricName, double value, Dictionary<string, string>? tags = null);
    void RecordHistogram(string metricName, double value, Dictionary<string, string>? tags = null);
    void TrackEvent(string eventName, Dictionary<string, string>? properties = null);
    void TrackDependency(string type, string name, DateTimeOffset start, TimeSpan duration, bool success);
}
```

### Business Metrics Examples

**Product Operations:**
```csharp
// Track product creation
_businessMetrics.TrackProductCreated(productId, productName, category);

// Counter: business.products.created
// Event: ProductCreated with properties
```

**Order Operations:**
```csharp
// Track order placement
_businessMetrics.TrackOrderPlaced(orderId, totalAmount, itemCount, customerId);

// Counter: business.orders.placed
// Histogram: business.orders.amount
// Histogram: business.orders.items
// Event: OrderPlaced with metrics
```

**Customer Operations:**
```csharp
// Track customer registration
_businessMetrics.TrackCustomerRegistered(customerId, customerType);

// Counter: business.customers.registered
// Event: CustomerRegistered
```

### Metric Naming Convention

```
{scope}.{entity}.{action}[.{status}]

Examples:
- business.products.created
- business.orders.placed
- business.orders.completed
- business.customers.login.success
- business.customers.login.failure
```

---

## Performance Monitoring

### Slow Request Detection

**Middleware:**
```csharp
if (stopwatch.ElapsedMilliseconds > slowRequestThreshold)
{
    _logger.LogWarning(
        "Slow request: {Method} {Path} took {ElapsedMilliseconds}ms",
        context.Request.Method,
        context.Request.Path,
        stopwatch.ElapsedMilliseconds);
}
```

**Configuration:**
```json
{
  "Performance": {
    "SlowRequestThresholdMs": 1000
  }
}
```

### MediatR Performance Tracking

**PerformanceBehaviour:**
```csharp
if (stopwatch.ElapsedMilliseconds > 1000)
{
    _logger.LogWarning(
        "Slow MediatR Request: {RequestName} took {ElapsedMilliseconds}ms",
        requestName,
        stopwatch.ElapsedMilliseconds);
}
```

---

## Audit Logging

### Purpose

Track sensitive operations for compliance and security:
- CREATE operations
- UPDATE operations
- DELETE operations
- Authentication events

### Middleware Configuration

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

### Audit Log Entry Schema

```json
{
  "AuditType": "SensitiveOperation",
  "RequestId": "abc123-def456",
  "Timestamp": "2024-02-16T10:30:45.123Z",
  "UserId": "john.doe@example.com",
  "UserEmail": "john.doe@example.com",
  "IpAddress": "192.168.1.100",
  "Method": "POST",
  "Path": "/api/products",
  "QueryString": "?includeDetails=true",
  "ResponseStatusCode": 201,
  "DurationMs": 234,
  "Success": true,
  "UserAgent": "Mozilla/5.0..."
}
```

### Audit Trail Queries

**Find all actions by user:**
```
UserId = 'john.doe@example.com'
```

**Find all failed operations:**
```
AuditType = 'SensitiveOperation' AND Success = false
```

**Find all deletes:**
```
Method = 'DELETE' AND AuditType = 'SensitiveOperation'
```

---

## Configuration

### appsettings.json (Base)

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "CycleStore": "Information"
      }
    },
    "WriteTo": [
      { "Name": "Console" },
      { "Name": "File", "Args": { "path": "logs/cyclestore-.log" } },
      { "Name": "Seq", "Args": { "serverUrl": "http://localhost:5341" } }
    ],
    "Enrich": [
      "FromLogContext",
      "WithMachineName",
      "WithThreadId",
      "WithExceptionDetails"
    ]
  }
}
```

### appsettings.Development.json

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug",
      "Override": {
        "Microsoft.EntityFrameworkCore": "Debug",
        "CycleStore": "Debug"
      }
    }
  }
}
```

### appsettings.Production.json

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "CycleStore": "Information"
      }
    },
    "WriteTo": [
      { "Name": "Console", "Args": { "restrictedToMinimumLevel": "Warning" } },
      { "Name": "File", "Args": { "retainedFileCountLimit": 90 } },
      { "Name": "ApplicationInsights" },
      { "Name": "Elasticsearch" }
    ]
  },
  "ApplicationInsights": {
    "ConnectionString": "InstrumentationKey=...;IngestionEndpoint=https://..."
  }
}
```

---

## Best Practices

### 1. Use Structured Logging

**✅ Do:**
```csharp
_logger.LogInformation(
    "User {UserId} purchased product {ProductId} for {Amount:C}",
    userId, productId, amount);
```

**❌ Don't:**
```csharp
_logger.LogInformation($"User {userId} purchased product {productId}");
```

### 2. Log at Appropriate Levels

**Information:** Business events
```csharp
_logger.LogInformation("Order {OrderId} shipped", orderId);
```

**Warning:** Recoverable issues
```csharp
_logger.LogWarning("Payment gateway responded slowly ({ElapsedMs}ms)", elapsed);
```

**Error:** Exceptions and errors
```csharp
_logger.LogError(ex, "Failed to process payment for order {OrderId}", orderId);
```

### 3. Include Context

Always include relevant identifiers:
```csharp
_logger.LogInformation(
    "Processing order {OrderId} for customer {CustomerId}",
    order.Id,
    order.CustomerId);
```

### 4. Use Semantic Properties

**✅ Do:**
```csharp
_logger.LogInformation(
    "Database query completed in {QueryDurationMs}ms",
    queryDuration.TotalMilliseconds);
```

**❌ Don't:**
```csharp
_logger.LogInformation("Query took {Duration}", queryDuration);
```

### 5. Avoid Logging in Loops

**❌ Don't:**
```csharp
foreach (var item in items)
{
    _logger.LogInformation("Processing item {ItemId}", item.Id);
}
```

**✅ Do:**
```csharp
_logger.LogInformation("Processing {ItemCount} items", items.Count);
foreach (var item in items)
{
    // Process without logging each iteration
}
_logger.LogInformation("Completed processing {ItemCount} items", items.Count);
```

### 6. Log Exceptions Properly

**✅ Do:**
```csharp
try
{
    // Code that might throw
}
catch (Exception ex)
{
    _logger.LogError(ex, "Failed to process order {OrderId}", orderId);
    throw;
}
```

**❌ Don't:**
```csharp
catch (Exception ex)
{
    _logger.LogError("Error: " + ex.Message);
    throw;
}
```

### 7. Use Scopes for Related Operations

```csharp
using (_logger.BeginScope("Processing order {OrderId}", orderId))
{
    _logger.LogInformation("Validating order");
    _logger.LogInformation("Charging payment");
    _logger.LogInformation("Sending confirmation");
}
```

---

## Monitoring Dashboards

### Seq Dashboard

**URL:** http://localhost:5341

**Key Queries:**
- Recent errors: `@Level = 'Error'`
- Slow requests: `ElapsedMilliseconds > 1000`
- Specific correlation: `CorrelationId = 'abc123'`

### Application Insights

**Azure Portal:** https://portal.azure.com

**Key Metrics:**
- Request rate and response times
- Failed requests
- Dependency calls (SQL, Redis, HTTP)
- Exception tracking
- Custom business metrics

### Kibana (Elasticsearch)

**URL:** http://localhost:5601

**Visualizations:**
- Log volume over time
- Error rate trends
- Top error messages
- Geographic distribution

---

## Troubleshooting

### No Logs Appearing

1. Check log level configuration
2. Verify Serilog configuration in appsettings
3. Check file permissions for log directory
4. Verify sink connections (Seq, Application Insights)

### Missing Correlation IDs

1. Ensure `RequestLoggingMiddleware` is registered first
2. Verify `LogContext.PushProperty` is used correctly
3. Check that `Enrich.FromLogContext()` is configured

### High Log Volume

1. Increase minimum log level in production
2. Use sampling for high-traffic endpoints
3. Exclude noisy namespaces in overrides
4. Enable adaptive sampling in Application Insights

---

## Compliance and Retention

### Log Retention Policy

| Log Type | Retention Period | Storage Location |
|----------|------------------|------------------|
| Application Logs | 90 days | File system / Seq |
| Error Logs | 365 days | File system |
| Audit Logs | 7 years | Separate audit database |
| Metrics | 90 days | Application Insights |

### GDPR Compliance

- Personal data is masked in logs
- Audit logs support right-to-erasure queries
- Log retention complies with data protection regulations

---

## Summary

CycleStore implements enterprise-grade logging and observability:

✅ **Structured logging** with Serilog
✅ **Distributed tracing** with correlation IDs
✅ **Multiple sinks** (Console, File, Seq, Application Insights, Elasticsearch)
✅ **Business metrics** tracking
✅ **Performance monitoring** for slow requests
✅ **Audit logging** for compliance
✅ **Sensitive data masking**
✅ **Environment-specific** configuration

For questions or issues, contact the platform team.
