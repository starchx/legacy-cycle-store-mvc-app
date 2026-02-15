using CycleStore.Domain.Entities;
using CycleStore.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Infrastructure.Data.Repositories;

/// <summary>
/// Repository implementation for Product aggregate root.
/// Provides data access operations for products using Entity Framework Core.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly CycleStoreDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public ProductRepository(CycleStoreDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc/>
    public async Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Product?> GetByProductNumberAsync(string productNumber, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productNumber))
            return null;

        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductNumber.Value == productNumber, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<Product>> GetBySubcategoryIdAsync(int subcategoryId, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.ProductSubcategoryId == subcategoryId)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<Product>> GetActiveProductsAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        return await _context.Products
            .AsNoTracking()
            .Where(p => !p.DiscontinuedDate.HasValue
                && p.SellStartDate <= now
                && (!p.SellEndDate.HasValue || p.SellEndDate.Value >= now))
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<Product>> GetByColorAsync(string color, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(color))
            return Array.Empty<Product>();

        return await _context.Products
            .AsNoTracking()
            .Where(p => p.Color != null && p.Color.ToLower() == color.ToLower())
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<Product>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.Price.ListPrice >= minPrice && p.Price.ListPrice <= maxPrice)
            .OrderBy(p => p.Price.ListPrice)
            .ThenBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<Product>> SearchByNameAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return Array.Empty<Product>();

        var lowerSearchTerm = searchTerm.ToLower();

        return await _context.Products
            .AsNoTracking()
            .Where(p => p.Name.ToLower().Contains(lowerSearchTerm))
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<Product>> GetProductsNeedingReorderAsync(CancellationToken cancellationToken = default)
    {
        // This is a placeholder implementation since we don't have inventory tracking yet
        // In a real system, this would join with an inventory table
        return await _context.Products
            .AsNoTracking()
            .Where(p => !p.DiscontinuedDate.HasValue)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<Product>> GetDiscontinuedProductsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.DiscontinuedDate.HasValue)
            .OrderByDescending(p => p.DiscontinuedDate)
            .ThenBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> ProductNumberExistsAsync(string productNumber, int? excludeProductId = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productNumber))
            return false;

        var query = _context.Products
            .AsNoTracking()
            .Where(p => p.ProductNumber.Value == productNumber);

        if (excludeProductId.HasValue)
        {
            query = query.Where(p => p.Id != excludeProductId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> ProductNameExistsAsync(string name, int? excludeProductId = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        var query = _context.Products
            .AsNoTracking()
            .Where(p => p.Name.ToLower() == name.ToLower());

        if (excludeProductId.HasValue)
        {
            query = query.Where(p => p.Id != excludeProductId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        await _context.Products.AddAsync(product, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        _context.Products.Update(product);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Products.CountAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<Product>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1)
            pageNumber = 1;

        if (pageSize < 1)
            pageSize = 10;

        return await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
}
