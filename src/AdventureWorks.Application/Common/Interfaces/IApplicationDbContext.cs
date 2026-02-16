using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    
    DbSet<ProductCategory> ProductCategories { get; }
    
    DbSet<ProductSubcategory> ProductSubcategories { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
