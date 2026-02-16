using System.Reflection;
using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.Data;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    
    public DbSet<ProductSubcategory> ProductSubcategories => Set<ProductSubcategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Ignore base event class - it's not an entity
        modelBuilder.Ignore<AdventureWorks.Domain.Common.BaseEvent>();
        
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
