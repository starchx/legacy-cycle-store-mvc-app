using CycleStore.Domain.Entities;
using CycleStore.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CycleStore.Infrastructure.Data.Repositories;

/// <summary>
/// Repository implementation for ProductCategory aggregate root.
/// Provides data access operations for categories and subcategories using Entity Framework Core.
/// </summary>
public class CategoryRepository : ICategoryRepository
{
    private readonly CycleStoreDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryRepository"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public CategoryRepository(CycleStoreDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    #region Category Methods

    /// <inheritdoc/>
    public async Task<ProductCategory?> GetCategoryByIdAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        return await _context.ProductCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == categoryId, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<ProductCategory?> GetCategoryByNameAsync(string categoryName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
            return null;

        return await _context.ProductCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Name.ToLower() == categoryName.ToLower(), cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<ProductCategory>> GetAllCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ProductCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> CategoryNameExistsAsync(string categoryName, int? excludeCategoryId = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
            return false;

        var query = _context.ProductCategories
            .AsNoTracking()
            .Where(c => c.Name.ToLower() == categoryName.ToLower());

        if (excludeCategoryId.HasValue)
        {
            query = query.Where(c => c.Id != excludeCategoryId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task AddCategoryAsync(ProductCategory category, CancellationToken cancellationToken = default)
    {
        if (category == null)
            throw new ArgumentNullException(nameof(category));

        await _context.ProductCategories.AddAsync(category, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task UpdateCategoryAsync(ProductCategory category, CancellationToken cancellationToken = default)
    {
        if (category == null)
            throw new ArgumentNullException(nameof(category));

        _context.ProductCategories.Update(category);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteCategoryAsync(ProductCategory category, CancellationToken cancellationToken = default)
    {
        if (category == null)
            throw new ArgumentNullException(nameof(category));

        _context.ProductCategories.Remove(category);
        await _context.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Subcategory Methods

    /// <inheritdoc/>
    public async Task<ProductSubcategory?> GetSubcategoryByIdAsync(int subcategoryId, CancellationToken cancellationToken = default)
    {
        return await _context.ProductSubcategories
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == subcategoryId, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<ProductSubcategory>> GetSubcategoriesByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        return await _context.ProductSubcategories
            .AsNoTracking()
            .Where(s => s.ProductCategoryId == categoryId)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<ProductSubcategory>> GetAllSubcategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ProductSubcategories
            .AsNoTracking()
            .OrderBy(s => s.ProductCategoryId)
            .ThenBy(s => s.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> SubcategoryNameExistsInCategoryAsync(int categoryId, string subcategoryName, int? excludeSubcategoryId = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(subcategoryName))
            return false;

        var query = _context.ProductSubcategories
            .AsNoTracking()
            .Where(s => s.ProductCategoryId == categoryId
                && s.Name.ToLower() == subcategoryName.ToLower());

        if (excludeSubcategoryId.HasValue)
        {
            query = query.Where(s => s.Id != excludeSubcategoryId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> GetSubcategoryCountByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        return await _context.ProductSubcategories
            .AsNoTracking()
            .CountAsync(s => s.ProductCategoryId == categoryId, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> GetProductCountBySubcategoryIdAsync(int subcategoryId, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.ProductSubcategoryId == subcategoryId, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task AddSubcategoryAsync(ProductSubcategory subcategory, CancellationToken cancellationToken = default)
    {
        if (subcategory == null)
            throw new ArgumentNullException(nameof(subcategory));

        await _context.ProductSubcategories.AddAsync(subcategory, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task UpdateSubcategoryAsync(ProductSubcategory subcategory, CancellationToken cancellationToken = default)
    {
        if (subcategory == null)
            throw new ArgumentNullException(nameof(subcategory));

        _context.ProductSubcategories.Update(subcategory);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteSubcategoryAsync(ProductSubcategory subcategory, CancellationToken cancellationToken = default)
    {
        if (subcategory == null)
            throw new ArgumentNullException(nameof(subcategory));

        _context.ProductSubcategories.Remove(subcategory);
        await _context.SaveChangesAsync(cancellationToken);
    }

    #endregion
}
