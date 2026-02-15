using CycleStore.Application.Common.Interfaces;
using CycleStore.Domain.Entities;
using CycleStore.Infrastructure.Data.Configurations;
using CycleStore.Infrastructure.Data.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Infrastructure.Data;

/// <summary>
/// Entity Framework Core database context for the CycleStore application.
/// Implements the ICycleStoreDbContext interface to provide data access functionality.
/// Configures entity mappings, relationships, and database schema.
/// </summary>
public class CycleStoreDbContext : DbContext, ICycleStoreDbContext
{
    private readonly AuditableEntityInterceptor _auditableEntityInterceptor;

    /// <summary>
    /// Gets or sets the DbSet for Product entities.
    /// </summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>
    /// Gets or sets the DbSet for ProductCategory entities.
    /// </summary>
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();

    /// <summary>
    /// Gets or sets the DbSet for ProductSubcategory entities.
    /// </summary>
    public DbSet<ProductSubcategory> ProductSubcategories => Set<ProductSubcategory>();

    /// <summary>
    /// Initializes a new instance of the <see cref="CycleStoreDbContext"/> class.
    /// </summary>
    /// <param name="options">The options to be used by the DbContext.</param>
    /// <param name="auditableEntityInterceptor">The interceptor for auditable entity tracking.</param>
    public CycleStoreDbContext(
        DbContextOptions<CycleStoreDbContext> options,
        AuditableEntityInterceptor auditableEntityInterceptor)
        : base(options)
    {
        _auditableEntityInterceptor = auditableEntityInterceptor;
    }

    /// <summary>
    /// Configures the schema and entity relationships using Fluent API.
    /// </summary>
    /// <param name="modelBuilder">The model builder used to construct the model.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations from the current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CycleStoreDbContext).Assembly);

        // Set default schema
        modelBuilder.HasDefaultSchema("Production");
    }

    /// <summary>
    /// Configures the database context options.
    /// Adds the auditable entity interceptor to track entity changes.
    /// </summary>
    /// <param name="optionsBuilder">The options builder used to configure the context.</param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        // Add the auditable entity interceptor
        optionsBuilder.AddInterceptors(_auditableEntityInterceptor);
    }

    /// <summary>
    /// Saves all changes made in this context to the database.
    /// The interceptor will automatically update audit fields before saving.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>The number of state entries written to the database.</returns>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}
