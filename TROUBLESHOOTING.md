# CycleStore Troubleshooting Guide

## Table of Contents

1. [Build and Compilation Issues](#build-and-compilation-issues)
2. [Database Issues](#database-issues)
3. [Runtime Errors](#runtime-errors)
4. [API Issues](#api-issues)
5. [Authentication and Authorization Issues](#authentication-and-authorization-issues)
6. [Performance Issues](#performance-issues)
7. [Deployment Issues](#deployment-issues)
8. [Docker Issues](#docker-issues)
9. [Testing Issues](#testing-issues)
10. [Common Error Messages](#common-error-messages)

## Build and Compilation Issues

### Issue: Solution won't build - missing NuGet packages

**Symptoms**:
```
error CS0246: The type or namespace name 'MediatR' could not be found
```

**Solutions**:
1. Restore NuGet packages:
   ```bash
   dotnet restore CycleStore.sln
   ```

2. Clear NuGet cache and restore:
   ```bash
   dotnet nuget locals all --clear
   dotnet restore
   ```

3. Check internet connection and NuGet sources:
   ```bash
   dotnet nuget list source
   ```

---

### Issue: Build fails with "CS1061: does not contain a definition"

**Symptoms**:
```
error CS1061: 'IAsset' does not contain a definition for 'MinifyCssFiles'
```

**Solution**:
- Update package versions in `.csproj` files
- Ensure compatible package versions across projects

---

### Issue: Multiple target framework errors

**Symptoms**:
```
error MSB4057: The target "Build" does not exist in the project
```

**Solution**:
```bash
# Clean solution
dotnet clean
# Build specific project
dotnet build CycleStore.Domain/CycleStore.Domain.csproj
```

---

## Database Issues

### Issue: Cannot connect to database

**Symptoms**:
```
SqlException: A network-related or instance-specific error occurred
```

**Solutions**:

1. **Verify SQL Server is running**:
   ```bash
   # Windows
   services.msc  # Check "SQL Server (MSSQLSERVER)" status

   # Linux/Mac with Docker
   docker ps  # Verify SQL Server container is running
   ```

2. **Check connection string**:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=CYCLE_STORE;Integrated Security=true;TrustServerCertificate=true"
     }
   }
   ```

3. **Test connection with sqlcmd**:
   ```bash
   sqlcmd -S localhost -d CYCLE_STORE -E -Q "SELECT 1"
   ```

4. **Common connection string issues**:
   - Wrong server name (should be `localhost` not `127.0.0.1` for named instances)
   - Missing `TrustServerCertificate=true` for local development
   - Firewall blocking port 1433

---

### Issue: Migrations fail to apply

**Symptoms**:
```
Failed executing DbCommand (0ms) [Parameters=[], CommandType='Text']
ALTER TABLE [Production].[Product] ADD...
```

**Solutions**:

1. **Check current migration status**:
   ```bash
   dotnet ef migrations list --project CycleStore.Infrastructure --startup-project CycleStore.Web
   ```

2. **Rollback to specific migration**:
   ```bash
   dotnet ef database update MigrationName --project CycleStore.Infrastructure --startup-project CycleStore.Web
   ```

3. **Remove last migration** (if not applied to database):
   ```bash
   dotnet ef migrations remove --project CycleStore.Infrastructure --startup-project CycleStore.Web
   ```

4. **Nuclear option** (⚠️ DESTROYS DATA):
   ```bash
   # Drop and recreate database
   dotnet ef database drop --project CycleStore.Infrastructure --startup-project CycleStore.Web
   dotnet ef database update --project CycleStore.Infrastructure --startup-project CycleStore.Web
   ```

---

### Issue: __EFMigrationsHistory table not found

**Solution**:
```sql
-- Manually create migrations history table
CREATE TABLE [__EFMigrationsHistory] (
    [MigrationId] nvarchar(150) NOT NULL,
    [ProductVersion] nvarchar(32) NOT NULL,
    CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
);
```

---

### Issue: Database timeout errors

**Symptoms**:
```
SqlException: Timeout expired. The timeout period elapsed prior to completion
```

**Solutions**:

1. **Increase command timeout** in connection string:
   ```
   Server=localhost;Database=CYCLE_STORE;CommandTimeout=120;
   ```

2. **Check for blocking queries**:
   ```sql
   SELECT * FROM sys.dm_exec_requests WHERE blocking_session_id > 0;
   ```

3. **Kill blocking process** (use cautiously):
   ```sql
   KILL <session_id>;
   ```

---

## Runtime Errors

### Issue: NullReferenceException in application

**Common Causes**:
- Missing dependency injection registration
- Null check missing in code
- Configuration value not set

**Debugging Steps**:

1. **Check DI registration**:
   ```csharp
   // In Program.cs, ensure service is registered
   builder.Services.AddScoped<IProductRepository, ProductRepository>();
   ```

2. **Check configuration**:
   ```bash
   # Verify appsettings values are present
   cat CycleStore.Web/appsettings.json
   ```

3. **Enable detailed errors** (development only):
   ```csharp
   app.UseDeveloperExceptionPage();
   ```

---

### Issue: InvalidOperationException: Unable to resolve service

**Symptoms**:
```
InvalidOperationException: Unable to resolve service for type 'IProductRepository'
```

**Solution**:
Check `Program.cs` for proper service registration:
```csharp
// Infrastructure services
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
```

---

### Issue: AutoMapper configuration errors

**Symptoms**:
```
AutoMapperConfigurationException: Unmapped members were found
```

**Solution**:
1. Check mapping profiles in `CycleStore.Application/Mappings/`
2. Verify all properties are mapped
3. Use `.ForMember()` to explicitly ignore properties:
   ```csharp
   CreateMap<Product, ProductDto>()
       .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
       .ForMember(dest => dest.InternalNotes, opt => opt.Ignore());
   ```

---

## API Issues

### Issue: API returns 404 Not Found

**Solutions**:

1. **Check route configuration**:
   ```csharp
   [Route("api/v{version:apiVersion}/[controller]")]
   public class ProductsController : ControllerBase
   ```

2. **Verify API versioning is configured**:
   ```csharp
   builder.Services.AddApiVersioning();
   ```

3. **Check middleware order in Program.cs**:
   ```csharp
   app.UseRouting();
   app.UseAuthentication();
   app.UseAuthorization();
   app.MapControllers();
   ```

4. **Test endpoint exists**:
   ```bash
   curl -v https://localhost:5001/api/v1/products
   ```

---

### Issue: API returns 500 Internal Server Error

**Debugging Steps**:

1. **Check application logs**:
   ```bash
   tail -f logs/cyclestore-{date}.log
   ```

2. **Enable detailed errors** (development):
   Add to `appsettings.Development.json`:
   ```json
   {
     "Logging": {
       "LogLevel": {
         "Default": "Debug",
         "Microsoft.AspNetCore": "Debug"
       }
     }
   }
   ```

3. **Check Exception Handling Middleware** is configured:
   ```csharp
   app.UseMiddleware<ExceptionHandlingMiddleware>();
   ```

---

### Issue: Swagger UI not loading

**Solutions**:

1. **Verify Swagger is configured**:
   ```csharp
   builder.Services.AddSwaggerGen();
   app.UseSwagger();
   app.UseSwaggerUI();
   ```

2. **Check if running in Development**:
   ```bash
   echo $ASPNETCORE_ENVIRONMENT  # Should be "Development"
   ```

3. **Access correct URL**:
   - Swagger JSON: `https://localhost:5001/swagger/v1/swagger.json`
   - Swagger UI: `https://localhost:5001/swagger`

---

## Authentication and Authorization Issues

### Issue: API returns 401 Unauthorized

**Common Causes**:
- Missing Authorization header
- Expired or invalid token
- Authentication not configured

**Solutions**:

1. **Check Authorization header**:
   ```bash
   curl -H "Authorization: Bearer YOUR_TOKEN_HERE" https://localhost:5001/api/v1/products
   ```

2. **Verify token is valid**:
   - Check token expiration at [jwt.io](https://jwt.io)
   - Ensure token was generated with correct secret key

3. **Check authentication middleware order**:
   ```csharp
   app.UseAuthentication();  // Must be BEFORE UseAuthorization
   app.UseAuthorization();
   ```

---

### Issue: API returns 403 Forbidden

**Cause**: User is authenticated but lacks required permissions.

**Solutions**:

1. **Check user roles**:
   ```sql
   SELECT * FROM AspNetUserRoles WHERE UserId = 'user-id';
   ```

2. **Verify policy requirements**:
   ```csharp
   [Authorize(Policy = "AdminOnly")]
   public class AdminController : ControllerBase
   ```

3. **Check policy configuration**:
   ```csharp
   builder.Services.AddAuthorization(options =>
   {
       options.AddPolicy("AdminOnly", policy =>
           policy.RequireRole("Administrator"));
   });
   ```

---

## Performance Issues

### Issue: Slow API response times

**Diagnostic Steps**:

1. **Enable response time logging**:
   Check logs for `RequestDuration` entries

2. **Check database query performance**:
   ```sql
   -- Find slow queries
   SELECT TOP 10
       qs.execution_count,
       qs.total_elapsed_time / qs.execution_count AS avg_elapsed_time_ms,
       SUBSTRING(st.text, (qs.statement_start_offset/2) + 1,
           ((CASE qs.statement_end_offset
               WHEN -1 THEN DATALENGTH(st.text)
               ELSE qs.statement_end_offset
           END - qs.statement_start_offset)/2) + 1) AS query_text
   FROM sys.dm_exec_query_stats AS qs
   CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) AS st
   ORDER BY avg_elapsed_time_ms DESC;
   ```

3. **Check for N+1 queries**:
   - Enable EF Core query logging
   - Look for excessive database round-trips
   - Use `.Include()` for related entities

**Solutions**:
- Add caching for frequently accessed data
- Optimize database queries with proper indexes
- Use pagination for large result sets
- Consider read replicas for read-heavy operations

---

### Issue: High memory usage

**Diagnostic Tools**:
```bash
# Linux
top -p $(pgrep -f CycleStore.Web)

# Windows
# Use Task Manager or Performance Monitor
```

**Common Causes**:
- Memory leaks (unclosed connections, event handlers)
- Large objects in memory
- Inefficient caching

**Solutions**:
- Profile application with dotMemory or PerfView
- Implement proper `Dispose()` patterns
- Use memory cache with size limits
- Employ pagination instead of loading all data

---

## Deployment Issues

### Issue: Application won't start after deployment

**Check These First**:

1. **Environment variables**:
   ```bash
   echo $ASPNETCORE_ENVIRONMENT
   echo $ConnectionStrings__DefaultConnection
   ```

2. **Application logs**:
   ```bash
   # Linux/Docker
   docker logs cyclestore-web

   # Windows
   # Check Event Viewer → Application logs
   ```

3. **Port availability**:
   ```bash
   netstat -tuln | grep 5000
   ```

---

### Issue: Connection string not found in production

**Solution**:
Set environment variables or use secrets manager:

```bash
# Linux/Docker
export ConnectionStrings__DefaultConnection="Server=prod-db;Database=CYCLE_STORE;..."

# Azure App Service
# Set in Application Settings in Azure Portal

# Docker Compose
# Add to environment section in docker-compose.yml
```

---

## Docker Issues

### Issue: Docker container exits immediately

**Debug Steps**:

1. **Check container logs**:
   ```bash
   docker logs cyclestore-web
   ```

2. **Run container interactively**:
   ```bash
   docker run -it --entrypoint /bin/bash cyclestore:latest
   ```

3. **Check Dockerfile**:
   - Verify ENTRYPOINT is correct
   - Ensure all required files are copied

---

### Issue: Cannot connect to SQL Server from Docker container

**Solution**:
Use host.docker.internal instead of localhost:

```bash
docker run -e ConnectionStrings__DefaultConnection="Server=host.docker.internal;Database=CYCLE_STORE;..."
```

---

## Testing Issues

### Issue: Tests fail with ".NET 8.0 not found"

**Solution**:
Install matching .NET SDK version:
```bash
# Check installed SDKs
dotnet --list-sdks

# Install .NET 8.0
# https://dotnet.microsoft.com/download/dotnet/8.0
```

---

### Issue: Integration tests fail - database not found

**Solution**:
Use in-memory database for tests:
```csharp
services.AddDbContext<CycleStoreDbContext>(options =>
    options.UseInMemoryDatabase("TestDb"));
```

---

## Common Error Messages

### "The ConnectionString property has not been initialized"

**Cause**: Connection string not configured or misspelled.

**Solution**:
Check `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CYCLE_STORE;..."
  }
}
```

---

### "An unhandled exception occurred while processing the request"

**Solution**:
1. Check application logs for stack trace
2. Enable detailed error messages in development
3. Check middleware pipeline configuration

---

### "CORS policy blocked the request"

**Solution**:
Configure CORS in `Program.cs`:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

app.UseCors("AllowAll");
```

---

### "Rate limit exceeded"

**Cause**: Too many requests from same IP.

**Solution**:
- Wait for rate limit window to reset (typically 1 minute)
- Request rate limit increase for your API key
- Implement exponential backoff in client

---

## Getting Help

If you've tried the solutions above and still have issues:

1. **Check existing issues**: [GitHub Issues](https://github.com/yourusername/legacy-cycle-store-mvc-app/issues)
2. **Enable detailed logging**: Set log level to `Debug` or `Trace`
3. **Create detailed bug report** with:
   - Steps to reproduce
   - Expected vs actual behavior
   - Environment details (OS, .NET version, etc.)
   - Relevant log entries
   - Screenshots if applicable

4. **Community Support**:
   - GitHub Discussions
   - Stack Overflow (tag: `clean-architecture`, `.net-core`)

---

**Document Version**: 1.0
**Last Updated**: February 2026
