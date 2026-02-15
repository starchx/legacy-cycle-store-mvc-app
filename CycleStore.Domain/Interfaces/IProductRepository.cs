using CycleStore.Domain.Entities;

namespace CycleStore.Domain.Interfaces;

/// <summary>
/// Repository interface for Product aggregate root.
/// Defines the contract for data access operations on products without exposing infrastructure concerns.
/// This interface belongs to the domain layer and will be implemented in the infrastructure layer.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Gets a product by its unique identifier.
    /// </summary>
    /// <param name="productId">The product ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product if found, null otherwise.</returns>
    Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a product by its product number.
    /// </summary>
    /// <param name="productNumber">The unique product number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product if found, null otherwise.</returns>
    Task<Product?> GetByProductNumberAsync(string productNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all products.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of all products.</returns>
    Task<IReadOnlyCollection<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets products by subcategory.
    /// </summary>
    /// <param name="subcategoryId">The subcategory ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of products in the specified subcategory.</returns>
    Task<IReadOnlyCollection<Product>> GetBySubcategoryIdAsync(int subcategoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active products (not discontinued and within sell date range).
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of active products.</returns>
    Task<IReadOnlyCollection<Product>> GetActiveProductsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets products by color.
    /// </summary>
    /// <param name="color">The product color.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of products with the specified color.</returns>
    Task<IReadOnlyCollection<Product>> GetByColorAsync(string color, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets products within a price range.
    /// </summary>
    /// <param name="minPrice">Minimum list price.</param>
    /// <param name="maxPrice">Maximum list price.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of products within the specified price range.</returns>
    Task<IReadOnlyCollection<Product>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches products by name (partial match, case-insensitive).
    /// </summary>
    /// <param name="searchTerm">The search term to match against product names.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of products matching the search term.</returns>
    Task<IReadOnlyCollection<Product>> SearchByNameAsync(string searchTerm, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets products with low inventory (below reorder point).
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of products that need to be reordered.</returns>
    Task<IReadOnlyCollection<Product>> GetProductsNeedingReorderAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets discontinued products.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of discontinued products.</returns>
    Task<IReadOnlyCollection<Product>> GetDiscontinuedProductsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a product number already exists.
    /// </summary>
    /// <param name="productNumber">The product number to check.</param>
    /// <param name="excludeProductId">Optional product ID to exclude from the check (for updates).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the product number exists, false otherwise.</returns>
    Task<bool> ProductNumberExistsAsync(string productNumber, int? excludeProductId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a product name already exists.
    /// </summary>
    /// <param name="name">The product name to check.</param>
    /// <param name="excludeProductId">Optional product ID to exclude from the check (for updates).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the product name exists, false otherwise.</returns>
    Task<bool> ProductNameExistsAsync(string name, int? excludeProductId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new product to the repository.
    /// </summary>
    /// <param name="product">The product to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing product in the repository.
    /// </summary>
    /// <param name="product">The product to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a product from the repository.
    /// </summary>
    /// <param name="product">The product to remove.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task DeleteAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the total count of products.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The total number of products.</returns>
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets paginated products.
    /// </summary>
    /// <param name="pageNumber">The page number (1-based).</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of products for the specified page.</returns>
    Task<IReadOnlyCollection<Product>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
