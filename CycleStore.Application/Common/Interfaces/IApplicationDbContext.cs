using CycleStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Application.Common.Interfaces;

/// <summary>
/// Defines the database context interface for the application layer.
/// Provides access to entity DbSets without exposing infrastructure details.
/// </summary>
public interface IApplicationDbContext
{
    /// <summary>
    /// Gets the DbSet for Product entities.
    /// </summary>
    DbSet<Product> Products { get; }

    /// <summary>
    /// Gets the DbSet for ProductCategory entities.
    /// </summary>
    DbSet<ProductCategory> ProductCategories { get; }

    /// <summary>
    /// Gets the DbSet for ProductSubcategory entities.
    /// </summary>
    DbSet<ProductSubcategory> ProductSubcategories { get; }
}
