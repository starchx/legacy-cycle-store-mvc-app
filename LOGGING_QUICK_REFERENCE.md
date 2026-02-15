# Logging Quick Reference Guide

Quick reference for common logging scenarios in CycleStore.

## Table of Contents
- [Basic Logging](#basic-logging)
- [Structured Logging](#structured-logging)
- [Correlation IDs](#correlation-ids)
- [Business Metrics](#business-metrics)
- [Performance Tracking](#performance-tracking)
- [Audit Logging](#audit-logging)
- [Common Queries](#common-queries)

---

## Basic Logging

### Inject Logger

```csharp
public class ProductService
{
    private readonly ILogger<ProductService> _logger;

    public ProductService(ILogger<ProductService> logger)
    {
        _logger = logger;
    }
}
```

### Log Levels

```csharp
// Debug - Development only
_logger.LogDebug("Detailed debugging information");

// Information - Normal flow
_logger.LogInformation("Product created successfully");

// Warning - Unusual but not error
_logger.LogWarning("Product inventory is low");

// Error - Error conditions
_logger.LogError(ex, "Failed to create product");

// Critical - Critical failures
_logger.LogCritical(ex, "Database connection lost");
```

---

## Structured Logging

### Message Templates

```csharp
// ✅ Good - Structured properties
_logger.LogInformation(
    "Order {OrderId} created by {CustomerId} with total {Total:C}",
    order.Id,
    order.CustomerId,
    order.Total);

// ❌ Bad - String interpolation
_logger.LogInformation($"Order {order.Id} created");
```

### Format Specifiers

```csharp
// Currency
_logger.LogInformation("Amount: {Amount:C}", 123.45);
// Output: Amount: $123.45

// Number with decimals
_logger.LogInformation("Percentage: {Percentage:P2}", 0.8756);
// Output: Percentage: 87.56%

// Date/Time
_logger.LogInformation("Date: {Date:yyyy-MM-dd}", DateTime.Now);
// Output: Date: 2024-02-16

// JSON serialization
_logger.LogInformation("Product: {@Product}", product);
// Output: Product: { "Id": 1, "Name": "Mountain Bike" }
```

### Destructuring

```csharp
// @ prefix serializes entire object
_logger.LogInformation("Created {@Product}", product);

// Without @ logs ToString()
_logger.LogInformation("Created {Product}", product);
```

---

## Correlation IDs

### Automatic in HTTP Context

```csharp
// Correlation ID is automatically added by RequestLoggingMiddleware
_logger.LogInformation("Processing request");
// Includes CorrelationId in log properties
```

### Manual Correlation

```csharp
using (LogContext.PushProperty("CorrelationId", correlationId))
{
    _logger.LogInformation("Processing background job");
    // All logs include CorrelationId
}
```

### Retrieve Correlation ID

```csharp
public class MyController : ControllerBase
{
    public IActionResult Get()
    {
        var correlationId = HttpContext.Items["CorrelationId"]?.ToString();
        // Use correlation ID
    }
}
```

---

## Business Metrics

### Inject Service

```csharp
public class ProductCommandHandler
{
    private readonly BusinessMetricsService _metrics;

    public ProductCommandHandler(BusinessMetricsService metrics)
    {
        _metrics = metrics;
    }
}
```

### Track Product Operations

```csharp
// Product created
_metrics.TrackProductCreated(
    productId: product.Id,
    productName: product.Name,
    category: product.Category.Name);

// Product updated
_metrics.TrackProductUpdated(
    productId: product.Id,
    productName: product.Name);

// Product deleted
_metrics.TrackProductDeleted(productId: product.Id);

// Product viewed
_metrics.TrackProductViewed(
    productId: product.Id,
    productName: product.Name);
```

### Track Order Operations

```csharp
// Order placed
_metrics.TrackOrderPlaced(
    orderId: order.Id,
    totalAmount: order.Total,
    itemCount: order.Items.Count,
    customerId: order.CustomerId);

// Order completed
_metrics.TrackOrderCompleted(
    orderId: order.Id,
    totalAmount: order.Total);

// Order cancelled
_metrics.TrackOrderCancelled(
    orderId: order.Id,
    reason: "Customer requested");
```

### Track Customer Operations

```csharp
// Customer registered
_metrics.TrackCustomerRegistered(
    customerId: customer.Id,
    customerType: "Individual");

// Customer login
_metrics.TrackCustomerLogin(
    customerId: customer.Id,
    success: true);
```

### Custom Metrics

```csharp
// Counter
_metricsService.IncrementCounter("cart.items.added", new Dictionary<string, string>
{
    { "productCategory", "Bikes" }
});

// Gauge (current value)
_metricsService.RecordGauge("inventory.stock.level", stockLevel);

// Histogram (distribution)
_metricsService.RecordHistogram("order.processing.time", elapsedMs);

// Custom event
_metricsService.TrackEvent("DiscountApplied",
    properties: new Dictionary<string, string>
    {
        { "discountCode", code },
        { "customerId", customerId }
    },
    metrics: new Dictionary<string, double>
    {
        { "discountAmount", amount }
    });
```

---

## Performance Tracking

### Track Slow Operations

```csharp
var stopwatch = Stopwatch.StartNew();

try
{
    // Your operation
    await ProcessOrderAsync(order);

    stopwatch.Stop();

    if (stopwatch.ElapsedMilliseconds > 1000)
    {
        _logger.LogWarning(
            "Slow operation: ProcessOrder took {ElapsedMs}ms for order {OrderId}",
            stopwatch.ElapsedMilliseconds,
            order.Id);
    }
}
catch (Exception ex)
{
    stopwatch.Stop();
    _logger.LogError(
        ex,
        "Operation failed after {ElapsedMs}ms for order {OrderId}",
        stopwatch.ElapsedMilliseconds,
        order.Id);
    throw;
}
```

### Automatic Performance Tracking

MediatR handlers automatically track performance via `PerformanceBehaviour`:

```csharp
// Slow requests (>1000ms) are automatically logged as warnings
public class CreateProductCommand : IRequest<ProductDto>
{
    // Your command
}
```

---

## Audit Logging

### Automatic Audit Logging

Sensitive endpoints are automatically audited by `AuditLoggingMiddleware`:

```json
{
  "AuditLogging": {
    "Enabled": true,
    "SensitiveEndpoints": [
      "/api/products",
      "/api/orders",
      "/api/customers"
    ]
  }
}
```

All POST, PUT, DELETE, PATCH requests to these endpoints are logged with:
- User information
- IP address
- Request/response details
- Timestamp
- Success/failure

### Manual Audit Logging

```csharp
_logger.LogInformation(
    "AUDIT: User {UserId} deleted product {ProductId} from {IpAddress}",
    userId,
    productId,
    ipAddress);
```

---

## Common Queries

### Seq Queries

```
// Find by correlation ID
CorrelationId = 'abc-123-def-456'

// Recent errors
@Level = 'Error' AND @Timestamp > Now() - 1h

// Slow requests
ElapsedMilliseconds > 1000

// Specific user actions
UserId = 'john.doe@example.com'

// Failed orders
@MessageTemplate LIKE '%Order%' AND @Level = 'Error'

// Database queries
SourceContext = 'Microsoft.EntityFrameworkCore.Database.Command'

// Business events
@MessageTemplate LIKE '%Product created%'
```

### Application Insights Queries (Kusto)

```kusto
// Failed requests
requests
| where success == false
| where timestamp > ago(1h)
| order by timestamp desc

// Slow requests
requests
| where duration > 1000
| where timestamp > ago(24h)
| summarize count() by name

// Exception rates
exceptions
| where timestamp > ago(1d)
| summarize count() by type
| order by count_ desc

// Custom events
customEvents
| where name == "ProductCreated"
| where timestamp > ago(1h)
| project timestamp, customDimensions

// Dependency calls
dependencies
| where duration > 1000
| where timestamp > ago(1h)
| project timestamp, name, duration, success
```

### Elasticsearch Queries (Kibana)

```json
// Find by correlation ID
{
  "query": {
    "match": {
      "Properties.CorrelationId": "abc-123-def-456"
    }
  }
}

// Recent errors
{
  "query": {
    "bool": {
      "must": [
        { "match": { "Level": "Error" } },
        { "range": { "@timestamp": { "gte": "now-1h" } } }
      ]
    }
  }
}

// Slow requests
{
  "query": {
    "range": {
      "Properties.ElapsedMilliseconds": { "gte": 1000 }
    }
  }
}
```

---

## Configuration Examples

### Enable Debug Logging for Specific Namespace

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "CycleStore.Application.Features.Products": "Debug"
      }
    }
  }
}
```

### Change Log File Location

```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "File",
        "Args": {
          "path": "/var/log/cyclestore/app.log",
          "rollingInterval": "Day"
        }
      }
    ]
  }
}
```

### Enable Seq in Development

```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "Seq",
        "Args": {
          "serverUrl": "http://localhost:5341",
          "apiKey": ""
        }
      }
    ]
  }
}
```

### Configure Application Insights

```json
{
  "ApplicationInsights": {
    "ConnectionString": "InstrumentationKey=xxx;IngestionEndpoint=https://xxx"
  }
}
```

---

## Best Practices Checklist

### ✅ Do:
- Use structured logging with message templates
- Include relevant context (IDs, user info)
- Log at appropriate levels
- Use correlation IDs for distributed tracing
- Track business metrics
- Mask sensitive data
- Use scopes for related operations

### ❌ Don't:
- Use string interpolation for log messages
- Log sensitive data (passwords, credit cards)
- Log in tight loops
- Catch and log without rethrowing
- Use generic exception messages
- Log entire objects without @ prefix
- Over-log in production

---

## Troubleshooting

### Logs not appearing

1. Check log level: `"Default": "Information"`
2. Verify sink configuration
3. Check file permissions
4. Ensure Serilog is configured in Program.cs

### Missing properties

1. Use message templates, not string interpolation
2. Verify `Enrich.FromLogContext()` is configured
3. Check property names match

### Performance issues

1. Increase minimum log level
2. Disable Debug logging in production
3. Use async sinks for I/O operations
4. Enable sampling for high-traffic endpoints

---

## Support

For issues or questions:
- Check: `/CycleStore.Web/Documentation/LOGGING.md`
- Seq Dashboard: http://localhost:5341
- Application Insights: Azure Portal

---

**Last Updated:** February 2024
