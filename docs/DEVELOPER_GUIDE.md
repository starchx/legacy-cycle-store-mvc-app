# Developer Guide: Adding New Features

## Overview

This guide explains how to add new features following Clean Architecture patterns in this solution.

## Adding a New Entity Feature

Follow these steps to add a complete CRUD feature for a new entity.

### 1. Domain Layer

**Create Entity** (`src/AdventureWorks.Domain/Entities/YourEntity.cs`):
```csharp
using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Entities;

public class YourEntity : BaseAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    // Add domain methods that enforce business rules
    public bool IsValid() => !string.IsNullOrEmpty(Name);
}
```

### 2. Application Layer

**Create Feature Folder Structure:**
```
src/AdventureWorks.Application/Features/YourEntities/
├── Commands/
│   ├── CreateYourEntity/
│   │   ├── CreateYourEntityCommand.cs
│   │   ├── CreateYourEntityCommandHandler.cs
│   │   └── CreateYourEntityCommandValidator.cs
│   ├── UpdateYourEntity/
│   └── DeleteYourEntity/
└── Queries/
    ├── GetYourEntity/
    ├── GetYourEntities/
    └── Common/
        └── YourEntityDto.cs
```

**Create DTO** (`Queries/Common/YourEntityDto.cs`):
```csharp
namespace AdventureWorks.Application.Features.YourEntities.Queries.Common;

public class YourEntityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
```

**Create Query** (`Queries/GetYourEntity/GetYourEntityQuery.cs`):
```csharp
using AdventureWorks.Application.Features.YourEntities.Queries.Common;

namespace AdventureWorks.Application.Features.YourEntities.Queries.GetYourEntity;

public record GetYourEntityQuery(int Id) : IRequest<YourEntityDto?>;
```

**Create Query Handler**:
```csharp
using AdventureWorks.Application.Common.Interfaces;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Features.YourEntities.Queries.GetYourEntity;

public class GetYourEntityQueryHandler : IRequestHandler<GetYourEntityQuery, YourEntityDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetYourEntityQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<YourEntityDto?> Handle(GetYourEntityQuery request, CancellationToken cancellationToken)
    {
        return await _context.YourEntities
            .Where(e => e.Id == request.Id)
            .ProjectTo<YourEntityDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
```

**Create Command** (`Commands/CreateYourEntity/CreateYourEntityCommand.cs`):
```csharp
namespace AdventureWorks.Application.Features.YourEntities.Commands.CreateYourEntity;

public record CreateYourEntityCommand : IRequest<int>
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
```

**Create Command Handler**:
```csharp
using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Domain.Entities;

namespace AdventureWorks.Application.Features.YourEntities.Commands.CreateYourEntity;

public class CreateYourEntityCommandHandler : IRequestHandler<CreateYourEntityCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateYourEntityCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateYourEntityCommand request, CancellationToken cancellationToken)
    {
        var entity = new YourEntity
        {
            Name = request.Name,
            Description = request.Description,
            RowGuid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow,
            CreatedDate = DateTime.UtcNow
        };

        _context.YourEntities.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
```

**Create Validator**:
```csharp
using FluentValidation;

namespace AdventureWorks.Application.Features.YourEntities.Commands.CreateYourEntity;

public class CreateYourEntityCommandValidator : AbstractValidator<CreateYourEntityCommand>
{
    public CreateYourEntityCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
    }
}
```

**Create AutoMapper Profile**:
```csharp
using AdventureWorks.Application.Features.YourEntities.Queries.Common;
using AdventureWorks.Domain.Entities;
using AutoMapper;

namespace AdventureWorks.Application.Common.Mappings;

public class YourEntityMappingProfile : Profile
{
    public YourEntityMappingProfile()
    {
        CreateMap<YourEntity, YourEntityDto>();
    }
}
```

### 3. Infrastructure Layer

**Add DbSet to IApplicationDbContext** (`Application/Common/Interfaces/IApplicationDbContext.cs`):
```csharp
DbSet<YourEntity> YourEntities { get; }
```

**Implement in ApplicationDbContext** (`Infrastructure/Data/ApplicationDbContext.cs`):
```csharp
public DbSet<YourEntity> YourEntities => Set<YourEntity>();
```

**Create Entity Configuration** (`Infrastructure/Data/Configurations/YourEntityConfiguration.cs`):
```csharp
using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdventureWorks.Infrastructure.Data.Configurations;

public class YourEntityConfiguration : IEntityTypeConfiguration<YourEntity>
{
    public void Configure(EntityTypeBuilder<YourEntity> builder)
    {
        builder.ToTable("YourEntity", "dbo");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(e => e.Description)
            .HasMaxLength(500);
        
        builder.Property(e => e.RowGuid)
            .IsRequired();
        
        builder.Property(e => e.ModifiedDate)
            .IsRequired();
        
        builder.HasIndex(e => e.Name);
    }
}
```

**Create Migration**:
```bash
dotnet ef migrations add AddYourEntity --project src/AdventureWorks.Infrastructure --startup-project src/AdventureWorks.Web
```

### 4. Web Layer

**Create Endpoint Group** (`Web/Endpoints/YourEntities.cs`):
```csharp
using AdventureWorks.Application.Features.YourEntities.Commands.CreateYourEntity;
using AdventureWorks.Application.Features.YourEntities.Commands.DeleteYourEntity;
using AdventureWorks.Application.Features.YourEntities.Commands.UpdateYourEntity;
using AdventureWorks.Application.Features.YourEntities.Queries.GetYourEntity;
using AdventureWorks.Application.Features.YourEntities.Queries.GetYourEntities;

namespace AdventureWorks.Web.Endpoints;

public class YourEntities : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/your-entities")
            .WithTags("YourEntities")
            .WithOpenApi();

        group.MapGet("/{id}", GetYourEntity)
            .WithName("GetYourEntity")
            .Produces<YourEntityDto>(200)
            .Produces(404);

        group.MapGet("/", GetYourEntities)
            .WithName("GetYourEntities")
            .Produces<List<YourEntityDto>>(200);

        group.MapPost("/", CreateYourEntity)
            .WithName("CreateYourEntity")
            .Produces<int>(201)
            .ProducesValidationProblem();

        group.MapPut("/{id}", UpdateYourEntity)
            .WithName("UpdateYourEntity")
            .Produces(204)
            .Produces(404)
            .ProducesValidationProblem();

        group.MapDelete("/{id}", DeleteYourEntity)
            .WithName("DeleteYourEntity")
            .Produces(204)
            .Produces(404);
    }

    private static async Task<Results<Ok<YourEntityDto>, NotFound>> GetYourEntity(
        ISender sender,
        int id)
    {
        var query = new GetYourEntityQuery(id);
        var result = await sender.Send(query);
        
        return result != null ? TypedResults.Ok(result) : TypedResults.NotFound();
    }

    private static async Task<Ok<List<YourEntityDto>>> GetYourEntities(
        ISender sender)
    {
        var query = new GetYourEntitiesQuery();
        var result = await sender.Send(query);
        return TypedResults.Ok(result);
    }

    private static async Task<Created<int>> CreateYourEntity(
        ISender sender,
        CreateYourEntityCommand command)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/api/your-entities/{id}", id);
    }

    private static async Task<Results<NoContent, NotFound, BadRequest>> UpdateYourEntity(
        ISender sender,
        int id,
        UpdateYourEntityCommand command)
    {
        if (id != command.Id)
        {
            return TypedResults.BadRequest();
        }

        await sender.Send(command);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteYourEntity(
        ISender sender,
        int id)
    {
        var command = new DeleteYourEntityCommand(id);
        await sender.Send(command);
        return TypedResults.NoContent();
    }
}
```

## Testing Your Feature

### Unit Test Example
```csharp
[Test]
public async Task Handle_ValidCommand_ReturnsId()
{
    // Arrange
    var context = new MockApplicationDbContext();
    var handler = new CreateYourEntityCommandHandler(context);
    var command = new CreateYourEntityCommand { Name = "Test Entity" };

    // Act
    var result = await handler.Handle(command, CancellationToken.None);

    // Assert
    result.ShouldBeGreaterThan(0);
    context.YourEntities.ShouldContain(e => e.Name == "Test Entity");
}
```

## Best Practices

1. **Always use abstractions**: Application layer uses interfaces, Infrastructure implements them
2. **Keep handlers focused**: Each handler does one thing
3. **Validate inputs**: Use FluentValidation for all commands and queries
4. **Use DTOs for queries**: Never return domain entities from queries
5. **Raise domain events**: Use domain events for significant business occurrences
6. **Test at every layer**: Unit tests for handlers, integration tests for database, acceptance tests for endpoints
7. **Follow naming conventions**: Consistent naming makes code navigable
8. **Document complex logic**: Add XML comments for business rules

## Common Patterns

### Pagination
```csharp
public record GetYourEntitiesQuery(int PageNumber = 1, int PageSize = 10) 
    : IRequest<PaginatedList<YourEntityDto>>;

public async Task<PaginatedList<YourEntityDto>> Handle(...)
{
    return await _context.YourEntities
        .OrderBy(e => e.Name)
        .ProjectTo<YourEntityDto>(_mapper.ConfigurationProvider)
        .PaginatedListAsync(request.PageNumber, request.PageSize);
}
```

### Filtering
```csharp
public record GetYourEntitiesQuery(string? SearchTerm, bool? IsActive) 
    : IRequest<List<YourEntityDto>>;

public async Task<List<YourEntityDto>> Handle(...)
{
    var query = _context.YourEntities.AsQueryable();

    if (!string.IsNullOrEmpty(request.SearchTerm))
    {
        query = query.Where(e => e.Name.Contains(request.SearchTerm));
    }

    if (request.IsActive.HasValue)
    {
        query = query.Where(e => e.IsActive == request.IsActive.Value);
    }

    return await query
        .ProjectTo<YourEntityDto>(_mapper.ConfigurationProvider)
        .ToListAsync(cancellationToken);
}
```

### Include Related Data
```csharp
return await _context.YourEntities
    .Include(e => e.RelatedEntity)
    .ThenInclude(r => r.NestedEntity)
    .Where(e => e.Id == request.Id)
    .ProjectTo<YourEntityDto>(_mapper.ConfigurationProvider)
    .FirstOrDefaultAsync(cancellationToken);
```

## Troubleshooting

### Build Errors
- Ensure all projects reference correct dependencies
- Check that namespace imports are correct
- Verify entity is added to IApplicationDbContext

### Runtime Errors
- Check connection string in appsettings.json
- Ensure database migrations are applied
- Verify validators are registered (automatic with assembly scanning)

### Validation Not Working
- Ensure FluentValidation validator exists and inherits AbstractValidator<T>
- Check ValidationBehaviour is registered in DependencyInjection.cs
- Verify validator is in correct assembly (Application layer)

## Additional Resources

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [MediatR Documentation](https://github.com/jbogard/MediatR)
- [FluentValidation Documentation](https://docs.fluentvalidation.net/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/ef/core/)
