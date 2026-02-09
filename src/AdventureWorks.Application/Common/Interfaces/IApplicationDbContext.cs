using AdventureWorks.Domain.Entities;

namespace AdventureWorks.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    IQueryable<Product> Products { get; }
    IQueryable<ProductCategory> ProductCategories { get; }
    IQueryable<ProductSubcategory> ProductSubcategories { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
