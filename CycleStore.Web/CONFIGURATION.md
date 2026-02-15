# CycleStore Configuration Guide

This document describes all configuration options available in the CycleStore application.

## Table of Contents

- [Configuration Files](#configuration-files)
- [Environment-Specific Settings](#environment-specific-settings)
- [Connection Strings](#connection-strings)
- [Application Settings](#application-settings)
- [Database Settings](#database-settings)
- [JWT Settings](#jwt-settings)
- [CORS Settings](#cors-settings)
- [Rate Limiting Settings](#rate-limiting-settings)
- [Caching Settings](#caching-settings)
- [Performance Settings](#performance-settings)
- [Audit Logging Settings](#audit-logging-settings)
- [API Versioning Settings](#api-versioning-settings)
- [Logging Settings](#logging-settings)
- [User Secrets (Development)](#user-secrets-development)
- [Production Secrets Management](#production-secrets-management)

---

## Configuration Files

The application uses a hierarchical configuration system with the following files:

1. **appsettings.json** - Base configuration (applies to all environments)
2. **appsettings.Development.json** - Development-specific overrides
3. **appsettings.Production.json** - Production-specific overrides
4. **User Secrets** - Sensitive data for local development (not in source control)
5. **Environment Variables** - Production secrets and deployment-specific settings
6. **Azure Key Vault** - Recommended for production secret management

### Configuration Loading Order (Later sources override earlier ones):

1. appsettings.json
2. appsettings.{Environment}.json
3. User Secrets (Development only)
4. Environment Variables
5. Command-line arguments

---

## Environment-Specific Settings

### Development Environment

- **Verbose logging**: Debug level for detailed troubleshooting
- **Sensitive data logging**: Enabled for EF Core queries
- **Detailed errors**: Enabled for debugging
- **Relaxed rate limits**: Higher limits for testing
- **Longer JWT expiration**: 120 minutes for convenience
- **User secrets**: Store sensitive data locally

### Production Environment

- **Minimal logging**: Warning/Error level only
- **Sensitive data logging**: Disabled for security
- **Detailed errors**: Disabled to prevent information disclosure
- **Strict rate limits**: Lower limits to prevent abuse
- **Short JWT expiration**: 30 minutes for security
- **Azure Key Vault**: Store secrets securely in cloud

---

## Connection Strings

### DefaultConnection

Primary SQL Server database connection string.

**Required**: Yes
**Type**: String
**Section**: `ConnectionStrings:DefaultConnection`

**Example (Development)**:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=CYCLE_STORE;Integrated Security=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
}
```

**Example (Production)**:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=prod-sql.database.windows.net;Database=CYCLE_STORE;User Id=#{DbUser}#;Password=#{DbPassword}#;Encrypt=true;TrustServerCertificate=false"
}
```

**Parameters**:
- `Server`: Database server hostname or IP
- `Database`: Database name (CYCLE_STORE)
- `Integrated Security`: Use Windows authentication (Development only)
- `User Id` / `Password`: SQL authentication (Production)
- `TrustServerCertificate`: Trust self-signed certificates (Development only)
- `MultipleActiveResultSets`: Allow multiple active result sets

### Redis

Redis distributed cache connection string (optional).

**Required**: No (falls back to in-memory cache)
**Type**: String
**Section**: `ConnectionStrings:Redis`

**Example**:
```json
"ConnectionStrings": {
  "Redis": "localhost:6379,password=mypassword,ssl=False,abortConnect=False"
}
```

**Parameters**:
- `host:port`: Redis server endpoint
- `password`: Authentication password (if required)
- `ssl`: Use SSL/TLS encryption
- `abortConnect`: Whether to abort on connection failure

---

## Application Settings

General application metadata and behavior.

**Section**: `Application`

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `Name` | string | Yes | "CycleStore API" | Application name for logs and docs |
| `Version` | string | Yes | "1.0.0" | Semantic version (major.minor.patch) |
| `Environment` | string | Yes | "Production" | Current environment name |
| `Description` | string | No | "CycleStore - Bicycle E-Commerce Platform" | API description |
| `ContactEmail` | string | No | null | Support contact email |
| `BaseUrl` | string | No | null | Application base URL |
| `ShowDetailedErrors` | bool | No | false | Show detailed error messages (Dev only) |
| `EnableApiDocumentation` | bool | No | true | Enable Swagger/OpenAPI docs |
| `EnableHealthChecks` | bool | No | true | Enable health check endpoints |

**Example**:
```json
"Application": {
  "Name": "CycleStore API",
  "Version": "1.0.0",
  "Environment": "Production",
  "Description": "CycleStore - Bicycle E-Commerce Platform",
  "ContactEmail": "support@cyclestore.com",
  "BaseUrl": "https://cyclestore.com",
  "ShowDetailedErrors": false,
  "EnableApiDocumentation": true,
  "EnableHealthChecks": true
}
```

---

## Database Settings

Entity Framework Core and database behavior configuration.

**Section**: `Database`

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `MaxRetryCount` | int | No | 3 | Maximum retry attempts for transient failures |
| `MaxRetryDelay` | int | No | 30 | Maximum delay in seconds between retries |
| `CommandTimeout` | int | No | 30 | Command timeout in seconds |
| `EnableSensitiveDataLogging` | bool | No | false | Log parameter values (Dev only - security risk!) |
| `EnableDetailedErrors` | bool | No | false | Show detailed EF Core errors |

**Example (Development)**:
```json
"Database": {
  "MaxRetryCount": 2,
  "MaxRetryDelay": 10,
  "CommandTimeout": 60,
  "EnableSensitiveDataLogging": true,
  "EnableDetailedErrors": true
}
```

**Example (Production)**:
```json
"Database": {
  "MaxRetryCount": 3,
  "MaxRetryDelay": 30,
  "CommandTimeout": 30,
  "EnableSensitiveDataLogging": false,
  "EnableDetailedErrors": false
}
```

---

## JWT Settings

JSON Web Token authentication configuration.

**Section**: `JwtSettings`

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `SecretKey` | string | **Yes** | - | Secret signing key (min 32 chars) **SENSITIVE!** |
| `Issuer` | string | **Yes** | - | Token issuer identifier |
| `Audience` | string | **Yes** | - | Token audience identifier |
| `ExpirationMinutes` | int | No | 60 | Access token lifetime (5-1440) |
| `RefreshTokenExpirationDays` | int | No | 7 | Refresh token lifetime (1-365) |
| `ClockSkewSeconds` | int | No | 300 | Clock skew tolerance |
| `RequireHttps` | bool | No | true | Require HTTPS (Production: true) |
| `ValidateLifetime` | bool | No | true | Validate token expiration |
| `ValidateIssuer` | bool | No | true | Validate token issuer |
| `ValidateAudience` | bool | No | true | Validate token audience |

**Example (Development)**:
```json
"JwtSettings": {
  "SecretKey": "DevelopmentSecretKeyThatIsAtLeast32CharactersLongForTesting!",
  "Issuer": "CycleStore.Api.Development",
  "Audience": "CycleStore.Client.Development",
  "ExpirationMinutes": 120,
  "RefreshTokenExpirationDays": 30
}
```

**Example (Production)**:
```json
"JwtSettings": {
  "SecretKey": "#{JwtSecretKey}#",
  "Issuer": "https://api.cyclestore.com",
  "Audience": "https://cyclestore.com",
  "ExpirationMinutes": 30,
  "RefreshTokenExpirationDays": 7,
  "RequireHttps": true
}
```

**⚠️ Security Notes**:
- **NEVER commit SecretKey to source control**
- Use User Secrets for development
- Use Azure Key Vault or environment variables for production
- Minimum 32 characters recommended for security
- Use cryptographically random generation

---

## CORS Settings

Cross-Origin Resource Sharing policy configuration.

**Section**: `Cors`

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `AllowedOrigins` | array | No | [] | Allowed web application origins |
| `ApiAllowedOrigins` | array | No | [] | Allowed API consumer origins |
| `MobileAllowedOrigins` | array | No | [] | Allowed mobile app origins |
| `AllowCredentials` | bool | No | true | Allow credentials in CORS requests |
| `PreflightMaxAgeSeconds` | int | No | 3600 | Preflight cache duration |

**Example**:
```json
"Cors": {
  "AllowedOrigins": [
    "http://localhost:3000",
    "https://cyclestore.com"
  ],
  "ApiAllowedOrigins": [
    "https://api.cyclestore.com",
    "https://app.cyclestore.com"
  ],
  "MobileAllowedOrigins": [
    "capacitor://localhost",
    "ionic://localhost"
  ],
  "AllowCredentials": true,
  "PreflightMaxAgeSeconds": 3600
}
```

---

## Rate Limiting Settings

API rate limiting and throttling configuration.

**Section**: `RateLimiting`

### Global Policy

Applied to all endpoints by default.

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `PermitLimit` | int | No | 1000 | Max requests per window |
| `WindowMinutes` | int | No | 1 | Time window duration |
| `QueueLimit` | int | No | 0 | Queue size when limit exceeded |

### Api Policy

Applied to `/api/*` endpoints.

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `PermitLimit` | int | No | 100 | Max requests per window |
| `WindowMinutes` | int | No | 1 | Time window duration |

### Auth Policy

Applied to authentication endpoints (`/api/auth/*`).

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `PermitLimit` | int | No | 5 | Max requests per window |
| `WindowMinutes` | int | No | 15 | Time window duration |

**Example (Development)**:
```json
"RateLimiting": {
  "Global": {
    "PermitLimit": 10000,
    "WindowMinutes": 1
  },
  "Api": {
    "PermitLimit": 1000,
    "WindowMinutes": 1
  },
  "Auth": {
    "PermitLimit": 50,
    "WindowMinutes": 15
  }
}
```

**Example (Production)**:
```json
"RateLimiting": {
  "Global": {
    "PermitLimit": 500,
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
```

---

## Caching Settings

Multi-tier caching configuration (Response, Output, Redis, Memory).

**Section**: `Caching`

### Response Caching

HTTP response caching middleware settings.

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `MaximumBodySize` | long | No | 1048576 | Max cached body size (bytes) |
| `SizeLimit` | long | No | 104857600 | Total cache size limit (bytes) |

### Output Caching

Endpoint-level output caching settings.

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `DefaultExpirationMinutes` | int | No | 5 | Default cache duration |
| `ProductsExpirationMinutes` | int | No | 10 | Product data cache duration |
| `CategoriesExpirationMinutes` | int | No | 30 | Category data cache duration |
| `StaticExpirationHours` | int | No | 24 | Static content cache duration |

### Redis Caching

Distributed cache (Redis) settings.

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `InstanceName` | string | No | "CycleStore:" | Key prefix for all cache entries |
| `ConnectTimeoutMs` | int | No | 5000 | Connection timeout |
| `SyncTimeoutMs` | int | No | 5000 | Sync operation timeout |
| `RetryOnFailure` | bool | No | true | Retry on connection failure |

### Memory Caching

In-memory cache fallback settings.

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `SizeLimit` | long | No | 104857600 | Max memory cache size (bytes) |
| `CompactionPercentage` | double | No | 0.25 | Cache compaction threshold (0-1) |
| `ExpirationScanFrequencyMinutes` | int | No | 5 | Expired item scan frequency |

**Example**:
```json
"Caching": {
  "Response": {
    "MaximumBodySize": 1048576,
    "SizeLimit": 104857600
  },
  "Output": {
    "DefaultExpirationMinutes": 5,
    "ProductsExpirationMinutes": 10,
    "CategoriesExpirationMinutes": 30,
    "StaticExpirationHours": 24
  },
  "Redis": {
    "InstanceName": "CycleStore:",
    "ConnectTimeoutMs": 5000,
    "SyncTimeoutMs": 5000,
    "RetryOnFailure": true
  },
  "Memory": {
    "SizeLimit": 104857600,
    "CompactionPercentage": 0.25,
    "ExpirationScanFrequencyMinutes": 5
  }
}
```

---

## Performance Settings

Performance monitoring and optimization configuration.

**Section**: `Performance`

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `SlowRequestThresholdMs` | int | No | 1000 | Threshold for logging slow requests |
| `EnableProfiling` | bool | No | false | Enable detailed performance profiling |
| `EnableCompression` | bool | No | true | Enable response compression |
| `CompressionMinimumBytes` | int | No | 4096 | Min size to trigger compression |

**Example (Development)**:
```json
"Performance": {
  "SlowRequestThresholdMs": 500,
  "EnableProfiling": true,
  "EnableCompression": true,
  "CompressionMinimumBytes": 4096
}
```

**Example (Production)**:
```json
"Performance": {
  "SlowRequestThresholdMs": 2000,
  "EnableProfiling": false,
  "EnableCompression": true,
  "CompressionMinimumBytes": 4096
}
```

---

## Audit Logging Settings

Security audit logging configuration for sensitive operations.

**Section**: `AuditLogging`

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `Enabled` | bool | No | true | Enable audit logging |
| `SensitiveEndpoints` | array | No | [] | Endpoints to audit log |
| `LogRequestBody` | bool | No | false | Log request payloads |
| `LogResponseBody` | bool | No | false | Log response payloads |
| `MaxBodySizeBytes` | int | No | 4096 | Max body size to log |

**Example**:
```json
"AuditLogging": {
  "Enabled": true,
  "SensitiveEndpoints": [
    "/api/products",
    "/api/categories",
    "/api/orders",
    "/api/customers",
    "/api/users",
    "/api/auth"
  ],
  "LogRequestBody": false,
  "LogResponseBody": false,
  "MaxBodySizeBytes": 4096
}
```

---

## API Versioning Settings

API versioning strategy configuration.

**Section**: `ApiVersioning`

| Setting | Type | Required | Default | Description |
|---------|------|----------|---------|-------------|
| `Method` | string | Yes | "UrlSegment" | Versioning method (UrlSegment, QueryString, Header, MediaType) |
| `DefaultVersion` | string | No | "1.0" | Default version when unspecified |
| `AssumeDefaultVersionWhenUnspecified` | bool | No | true | Use default if not specified |
| `ReportApiVersions` | bool | No | true | Report versions in headers |

**Example**:
```json
"ApiVersioning": {
  "Method": "UrlSegment",
  "DefaultVersion": "1.0",
  "AssumeDefaultVersionWhenUnspecified": true,
  "ReportApiVersions": true
}
```

**Versioning Methods**:
- **UrlSegment**: `/api/v1/products` (Recommended)
- **QueryString**: `/api/products?api-version=1.0`
- **Header**: `X-API-Version: 1.0`
- **MediaType**: `Accept: application/json;v=1.0`

---

## Logging Settings

Serilog structured logging configuration.

**Section**: `Serilog`

### Minimum Levels

| Setting | Type | Description |
|---------|------|-------------|
| `Default` | string | Default minimum level (Debug, Information, Warning, Error) |
| `Override:Microsoft` | string | Override for Microsoft.* namespaces |
| `Override:Microsoft.EntityFrameworkCore` | string | Override for EF Core |
| `Override:Microsoft.AspNetCore` | string | Override for ASP.NET Core |
| `Override:System` | string | Override for System.* namespaces |

### Write Targets

**Console**: Write to console output
- `outputTemplate`: Log message format
- `restrictedToMinimumLevel`: Minimum level for this sink

**File**: Write to rolling files
- `path`: Log file path (supports rolling placeholders)
- `rollingInterval`: Day, Hour, etc.
- `retainedFileCountLimit`: Max files to keep
- `fileSizeLimitBytes`: Max file size
- `outputTemplate`: Log message format

**Example (Development)**:
```json
"Serilog": {
  "MinimumLevel": {
    "Default": "Debug",
    "Override": {
      "Microsoft": "Information",
      "Microsoft.EntityFrameworkCore": "Debug",
      "Microsoft.AspNetCore": "Information",
      "System": "Information"
    }
  },
  "WriteTo": [
    {
      "Name": "Console",
      "Args": {
        "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}"
      }
    },
    {
      "Name": "File",
      "Args": {
        "path": "logs/cyclestore-.txt",
        "rollingInterval": "Day"
      }
    }
  ]
}
```

**Example (Production)**:
```json
"Serilog": {
  "MinimumLevel": {
    "Default": "Warning",
    "Override": {
      "Microsoft": "Error",
      "Microsoft.EntityFrameworkCore": "Warning",
      "Microsoft.AspNetCore": "Error",
      "System": "Error",
      "CycleStore": "Information"
    }
  },
  "WriteTo": [
    {
      "Name": "Console",
      "Args": {
        "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
        "restrictedToMinimumLevel": "Warning"
      }
    },
    {
      "Name": "File",
      "Args": {
        "path": "/var/log/cyclestore/cyclestore-.txt",
        "rollingInterval": "Day",
        "retainedFileCountLimit": 30,
        "fileSizeLimitBytes": 104857600,
        "restrictedToMinimumLevel": "Warning"
      }
    }
  ]
}
```

---

## User Secrets (Development)

For local development, store sensitive configuration in User Secrets.

### Initialize User Secrets

```bash
cd CycleStore.Web
dotnet user-secrets init
```

### Set Secrets

```bash
# JWT Secret Key
dotnet user-secrets set "JwtSettings:SecretKey" "YourSecretKeyHere"

# Database Connection String
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=CYCLE_STORE;..."

# Redis Connection String
dotnet user-secrets set "ConnectionStrings:Redis" "localhost:6379,password=..."
```

### List Secrets

```bash
dotnet user-secrets list
```

### Remove Secrets

```bash
dotnet user-secrets remove "JwtSettings:SecretKey"
```

### Clear All Secrets

```bash
dotnet user-secrets clear
```

---

## Production Secrets Management

### Environment Variables

Set sensitive configuration via environment variables:

```bash
export ConnectionStrings__DefaultConnection="Server=prod-sql;..."
export JwtSettings__SecretKey="ProductionSecretKey..."
export ConnectionStrings__Redis="prod-redis:6379,password=..."
```

**Note**: Use double underscores (`__`) to represent nested configuration.

### Azure Key Vault (Recommended)

1. **Install Package**:
```bash
dotnet add package Azure.Extensions.AspNetCore.Configuration.Secrets
```

2. **Configure in Program.cs**:
```csharp
builder.Configuration.AddAzureKeyVault(
    new Uri($"https://{keyVaultName}.vault.azure.net/"),
    new DefaultAzureCredential());
```

3. **Store Secrets in Key Vault**:
```bash
az keyvault secret set --vault-name "cyclestore-kv" \
  --name "JwtSettings--SecretKey" \
  --value "YourProductionSecretKey"

az keyvault secret set --vault-name "cyclestore-kv" \
  --name "ConnectionStrings--DefaultConnection" \
  --value "Server=prod-sql;..."
```

### Azure App Service Configuration

For Azure App Service, add configuration in Azure Portal:

1. Go to **Configuration** → **Application Settings**
2. Add settings:
   - Name: `JwtSettings__SecretKey`
   - Value: Your secret key
   - Deployment slot setting: ✓ (if using slots)

### Docker Environment Variables

In docker-compose.yml or Kubernetes ConfigMap/Secrets:

```yaml
environment:
  - ASPNETCORE_ENVIRONMENT=Production
  - ConnectionStrings__DefaultConnection=Server=db;Database=CYCLE_STORE;...
  - JwtSettings__SecretKey=${JWT_SECRET_KEY}
  - ConnectionStrings__Redis=redis:6379
```

---

## Configuration Validation

The application validates all configuration on startup using Data Annotations.

### Validation Rules

- **Required fields**: Must be present and non-empty
- **String length**: Minimum/maximum length constraints
- **Numeric ranges**: Min/max value constraints
- **Format validation**: Email, URL, regex patterns
- **Custom validation**: Business rule validation

### Validation Errors

If validation fails, the application will:
1. Log the validation error details
2. Throw an `InvalidOperationException`
3. Prevent application startup

**Example Error**:
```
Configuration validation failed for JwtSettings:
  JwtSettings: JWT SecretKey must be at least 32 characters long
```

### Troubleshooting

If you encounter configuration validation errors:

1. Check the error message for which setting failed
2. Verify the setting exists in appsettings.json or environment variables
3. Ensure the value meets validation constraints (length, range, format)
4. Check for typos in section names (case-sensitive)
5. Verify nested settings use correct separators (`:` in JSON, `__` in env vars)

---

## Migration from Web.config

The legacy application used XML-based Web.config. Here's the migration mapping:

### Web.config → appsettings.json

| Web.config | appsettings.json |
|------------|------------------|
| `<connectionStrings>` | `ConnectionStrings` section |
| `<appSettings>` | Various sections (Application, etc.) |
| `<authentication mode="Forms">` | JWT authentication in `JwtSettings` |
| `<membership>` | ASP.NET Core Identity (separate config) |
| `<customErrors>` | Exception handling middleware |
| `<compilation debug="true">` | ASPNETCORE_ENVIRONMENT=Development |

### Forms Authentication → JWT

| Forms Auth (Web.config) | JWT (appsettings.json) |
|-------------------------|------------------------|
| `loginUrl` | N/A (API-based auth) |
| `timeout="43200"` | `ExpirationMinutes` |
| `protection="All"` | JWT encryption + signing |
| `slidingExpiration` | Refresh tokens |

---

## Best Practices

### Security

1. **Never commit secrets**: Use User Secrets or Key Vault
2. **Use HTTPS in production**: Set `RequireHttps: true`
3. **Rotate secrets regularly**: Update JWT keys periodically
4. **Minimize secret scope**: Grant least privilege access
5. **Monitor secret access**: Enable audit logging

### Performance

1. **Enable caching**: Use Redis for distributed scenarios
2. **Set appropriate timeouts**: Balance reliability vs performance
3. **Configure compression**: Reduce bandwidth usage
4. **Monitor slow requests**: Tune `SlowRequestThresholdMs`
5. **Use connection pooling**: Enable `MultipleActiveResultSets`

### Maintainability

1. **Document changes**: Update this file when adding settings
2. **Use validation**: Add Data Annotations to new settings
3. **Environment parity**: Keep dev/prod configs in sync
4. **Version control**: Track appsettings.json (exclude secrets)
5. **Configuration as code**: Use strongly-typed classes

---

## Support

For configuration issues or questions:

- **Documentation**: See this file and inline code documentation
- **Email**: support@cyclestore.com
- **Logs**: Check application logs for validation errors
- **Issue Tracker**: Report bugs and request features

---

**Last Updated**: 2024-02-16
**Version**: 1.0.0
