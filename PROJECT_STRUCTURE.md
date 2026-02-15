# CycleStore Clean Architecture - Project Structure

**Last Updated:** February 16, 2025

---

## Solution Overview

```
CycleStore.sln
├── CycleStore.Domain/              ← Core Business Logic (No Dependencies)
├── CycleStore.Application/         ← Use Cases & CQRS (Depends: Domain)
├── CycleStore.Infrastructure/      ← Data & External Services (Depends: Application, Domain)
└── CycleStore.Web/                 ← Presentation Layer (Depends: Application, Infrastructure)
```

---

## 1. CycleStore.Domain (Core Layer)

**Purpose:** Pure business logic with no external dependencies

```
CycleStore.Domain/
├── Entities/
│   ├── Product.cs
│   ├── ProductCategory.cs
│   └── ProductSubcategory.cs
├── ValueObjects/
│   └── (Money, ProductName, etc.)
├── Events/
│   └── (Domain events)
├── Exceptions/
│   └── (Business rule violations)
├── Enums/
│   └── (Product status, etc.)
├── Constants/
│   └── (Business constants)
└── Interfaces/
    ├── IProductRepository.cs
    └── (Other repository interfaces)
```

**Key Points:**
- ✅ No external dependencies
- ✅ Contains only business logic
- ✅ Entities are rich with behavior
- ✅ Repository interfaces defined here

---

## 2. CycleStore.Application (Use Cases Layer)

**Purpose:** Application business rules and orchestration

```
CycleStore.Application/
├── Features/
│   ├── Products/
│   │   ├── Commands/
│   │   │   ├── CreateProduct/
│   │   │   │   ├── CreateProductCommand.cs
│   │   │   │   ├── CreateProductCommandHandler.cs
│   │   │   │   └── CreateProductCommandValidator.cs
│   │   │   └── UpdateProduct/
│   │   └── Queries/
│   │       ├── GetProduct/
│   │       │   ├── GetProductQuery.cs
│   │       │   └── GetProductQueryHandler.cs
│   │       └── GetProducts/
│   ├── Categories/
│   │   └── (Similar structure)
│   └── Subcategories/
│       └── (Similar structure)
└── Common/
    ├── Behaviours/
    │   ├── ValidationBehaviour.cs
    │   ├── LoggingBehaviour.cs
    │   └── PerformanceBehaviour.cs
    ├── Interfaces/
    │   ├── IApplicationDbContext.cs
    │   └── IDateTime.cs
    ├── Mappings/
    │   └── MappingProfile.cs
    ├── Models/
    │   ├── ProductDto.cs
    │   └── (Other DTOs)
    ├── Exceptions/
    │   ├── ValidationException.cs
    │   └── NotFoundException.cs
    └── Validators/
        └── (Shared validators)
```

**Key Points:**
- ✅ Depends only on Domain
- ✅ Uses MediatR for CQRS
- ✅ FluentValidation for validation
- ✅ AutoMapper for DTOs
- ✅ Feature-based organization

**Packages:**
- MediatR 12.4.1
- FluentValidation 11.11.0
- AutoMapper 12.0.1

---

## 3. CycleStore.Infrastructure (External Concerns Layer)

**Purpose:** Data access, external services, file system, APIs

```
CycleStore.Infrastructure/
├── Data/
│   ├── ApplicationDbContext.cs
│   ├── Configurations/
│   │   ├── ProductConfiguration.cs
│   │   ├── ProductCategoryConfiguration.cs
│   │   └── ProductSubcategoryConfiguration.cs
│   ├── Migrations/
│   │   └── (EF Core migrations)
│   ├── Interceptors/
│   │   └── AuditableEntityInterceptor.cs
│   └── Repositories/
│       ├── ProductRepository.cs
│       └── (Other repository implementations)
├── Identity/
│   ├── ApplicationUser.cs
│   └── IdentityService.cs
└── Services/
    ├── DateTimeService.cs
    └── (Other external service implementations)
```

**Key Points:**
- ✅ Implements Application interfaces
- ✅ Contains EF Core DbContext
- ✅ Repository pattern implementations
- ✅ ASP.NET Core Identity setup
- ✅ External service integrations

**Packages:**
- Microsoft.EntityFrameworkCore 8.0.0
- Microsoft.EntityFrameworkCore.SqlServer 8.0.0
- Microsoft.EntityFrameworkCore.Design 8.0.0
- Microsoft.EntityFrameworkCore.Tools 8.0.0
- Microsoft.AspNetCore.Identity.EntityFrameworkCore 8.0.0

---

## 4. CycleStore.Web (Presentation Layer)

**Purpose:** User interface, HTTP concerns, routing

```
CycleStore.Web/
├── Controllers/
│   ├── HomeController.cs
│   ├── ProductsController.cs
│   └── CategoriesController.cs
├── Views/
│   ├── Home/
│   ├── Products/
│   └── Shared/
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── images/
├── Filters/
│   ├── ApiExceptionFilterAttribute.cs
│   └── ModelValidationFilter.cs
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── Configuration/
│   └── (Configuration classes)
├── Extensions/
│   ├── ServiceCollectionExtensions.cs
│   └── ApplicationBuilderExtensions.cs
└── Program.cs
```

**Key Points:**
- ✅ Depends on Application and Infrastructure
- ✅ ASP.NET Core 8.0 MVC
- ✅ Thin controllers (delegate to MediatR)
- ✅ Dependency injection configured here

**Packages:**
- Microsoft.AspNetCore.Mvc.NewtonsoftJson 8.0.0
- Microsoft.VisualStudio.Web.CodeGeneration.Design 8.0.0

---

## Dependency Flow

```
┌─────────────────────────────────────────────────────┐
│                   CycleStore.Web                    │
│              (Presentation Layer)                   │
│  - Controllers                                      │
│  - Views                                            │
│  - Middleware                                       │
└────────────────┬────────────────┬───────────────────┘
                 │                │
                 ▼                ▼
    ┌───────────────────┐  ┌──────────────────────┐
    │ CycleStore.       │  │  CycleStore.         │
    │ Application       │◄─┤  Infrastructure      │
    │                   │  │                      │
    │ - Commands        │  │ - DbContext          │
    │ - Queries         │  │ - Repositories       │
    │ - DTOs            │  │ - Identity           │
    │ - Validators      │  │ - Services           │
    └────────┬──────────┘  └──────────────────────┘
             │
             ▼
    ┌────────────────────┐
    │  CycleStore.Domain │
    │                    │
    │ - Entities         │
    │ - ValueObjects     │
    │ - Interfaces       │
    │ - Events           │
    │                    │
    │ NO DEPENDENCIES    │
    └────────────────────┘
```

---

## Project References

### Domain
```xml
<!-- No dependencies -->
```

### Application
```xml
<ItemGroup>
  <ProjectReference Include="..\CycleStore.Domain\CycleStore.Domain.csproj" />
</ItemGroup>
```

### Infrastructure
```xml
<ItemGroup>
  <ProjectReference Include="..\CycleStore.Application\CycleStore.Application.csproj" />
  <ProjectReference Include="..\CycleStore.Domain\CycleStore.Domain.csproj" />
</ItemGroup>
```

### Web
```xml
<ItemGroup>
  <ProjectReference Include="..\CycleStore.Application\CycleStore.Application.csproj" />
  <ProjectReference Include="..\CycleStore.Infrastructure\CycleStore.Infrastructure.csproj" />
</ItemGroup>
```

---

## Build Commands

### Build All Projects
```bash
dotnet build CycleStore.sln
```

### Build Individual Projects
```bash
dotnet build CycleStore.Domain/CycleStore.Domain.csproj
dotnet build CycleStore.Application/CycleStore.Application.csproj
dotnet build CycleStore.Infrastructure/CycleStore.Infrastructure.csproj
dotnet build CycleStore.Web/CycleStore.Web.csproj
```

### Run Web Application
```bash
dotnet run --project CycleStore.Web/CycleStore.Web.csproj
```

### Run Tests (when available)
```bash
dotnet test CycleStore.sln
```

---

## Development Workflow

### Adding a New Feature

1. **Define Domain Entity** (CycleStore.Domain)
   ```csharp
   // Domain/Entities/MyEntity.cs
   public class MyEntity { ... }
   ```

2. **Create Repository Interface** (CycleStore.Domain)
   ```csharp
   // Domain/Interfaces/IMyEntityRepository.cs
   public interface IMyEntityRepository { ... }
   ```

3. **Create Commands/Queries** (CycleStore.Application)
   ```csharp
   // Application/Features/MyEntities/Commands/CreateMyEntity/
   public record CreateMyEntityCommand : IRequest<int>;
   public class CreateMyEntityCommandHandler : IRequestHandler<...> { ... }
   public class CreateMyEntityCommandValidator : AbstractValidator<...> { ... }
   ```

4. **Implement Repository** (CycleStore.Infrastructure)
   ```csharp
   // Infrastructure/Data/Repositories/MyEntityRepository.cs
   public class MyEntityRepository : IMyEntityRepository { ... }
   ```

5. **Create Controller** (CycleStore.Web)
   ```csharp
   // Web/Controllers/MyEntitiesController.cs
   public class MyEntitiesController : Controller { ... }
   ```

---

## Testing Strategy

```
CycleStore.Tests/
├── CycleStore.Domain.Tests/           # Unit tests for domain logic
├── CycleStore.Application.Tests/      # Unit tests for use cases
├── CycleStore.Infrastructure.Tests/   # Integration tests for data access
└── CycleStore.Web.Tests/              # Integration tests for API
```

---

## Configuration Files

| File | Purpose |
|------|---------|
| `Directory.Build.props` | Solution-wide build settings |
| `.editorconfig` | Coding standards enforcement |
| `CycleStore.sln` | Solution file (4 projects) |
| `appsettings.json` | Runtime configuration |
| `appsettings.Development.json` | Development overrides |

---

## Key Principles

### ✅ Dependency Inversion
- High-level modules (Application) don't depend on low-level modules (Infrastructure)
- Both depend on abstractions (Domain interfaces)

### ✅ Separation of Concerns
- Each layer has single responsibility
- Changes in one layer minimally impact others

### ✅ Testability
- Domain can be tested without database
- Application can be tested with mocked repositories
- Controllers can be tested with mocked MediatR

### ✅ CQRS Pattern
- Commands for writes (CreateProductCommand)
- Queries for reads (GetProductQuery)
- Clear separation of concerns

---

## Status: Ready for Development

**Current State:**
- ✅ Project structure complete
- ✅ Dependencies configured
- ✅ NuGet packages installed
- ✅ Folder structures created
- ⏳ Code migration in progress

**Next Steps:**
- Step 4: Populate Domain layer
- Step 5: Populate Application layer
- Step 6: Populate Infrastructure layer
- Step 7: Update Web layer

---

**Document Version:** 1.0
**Created:** February 16, 2025
