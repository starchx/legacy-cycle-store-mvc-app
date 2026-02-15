using CycleStore.Domain.Entities;

namespace CycleStore.Domain.Interfaces;

/// <summary>
/// Repository interface for ProductCategory aggregate root.
/// Defines the contract for data access operations on categories and subcategories.
/// This interface belongs to the domain layer and will be implemented in the infrastructure layer.
/// </summary>
public interface ICategoryRepository
{
    /// <summary>
    /// Gets a category by its unique identifier.
    /// </summary>
    /// <param name="categoryId">The category ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The category if found, null otherwise.</returns>
    Task<ProductCategory?> GetCategoryByIdAsync(int categoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a category by its name.
    /// </summary>
    /// <param name="categoryName">The category name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The category if found, null otherwise.</returns>
    Task<ProductCategory?> GetCategoryByNameAsync(string categoryName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all categories.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of all categories.</returns>
    Task<IReadOnlyCollection<ProductCategory>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a subcategory by its unique identifier.
    /// </summary>
    /// <param name="subcategoryId">The subcategory ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The subcategory if found, null otherwise.</returns>
    Task<ProductSubcategory?> GetSubcategoryByIdAsync(int subcategoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all subcategories for a specific category.
    /// </summary>
    /// <param name="categoryId">The category ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of subcategories belonging to the specified category.</returns>
    Task<IReadOnlyCollection<ProductSubcategory>> GetSubcategoriesByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all subcategories.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of all subcategories.</returns>
    Task<IReadOnlyCollection<ProductSubcategory>> GetAllSubcategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a category name already exists.
    /// </summary>
    /// <param name="categoryName">The category name to check.</param>
    /// <param name="excludeCategoryId">Optional category ID to exclude from the check (for updates).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the category name exists, false otherwise.</returns>
    Task<bool> CategoryNameExistsAsync(string categoryName, int? excludeCategoryId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a subcategory name already exists within a category.
    /// </summary>
    /// <param name="categoryId">The category ID.</param>
    /// <param name="subcategoryName">The subcategory name to check.</param>
    /// <param name="excludeSubcategoryId">Optional subcategory ID to exclude from the check (for updates).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the subcategory name exists within the category, false otherwise.</returns>
    Task<bool> SubcategoryNameExistsInCategoryAsync(int categoryId, string subcategoryName, int? excludeSubcategoryId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the count of subcategories in a category.
    /// </summary>
    /// <param name="categoryId">The category ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of subcategories in the category.</returns>
    Task<int> GetSubcategoryCountByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the count of products in a subcategory.
    /// </summary>
    /// <param name="subcategoryId">The subcategory ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of products in the subcategory.</returns>
    Task<int> GetProductCountBySubcategoryIdAsync(int subcategoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new category to the repository.
    /// </summary>
    /// <param name="category">The category to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task AddCategoryAsync(ProductCategory category, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing category in the repository.
    /// </summary>
    /// <param name="category">The category to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task UpdateCategoryAsync(ProductCategory category, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a category from the repository.
    /// Note: Should validate business rules before deletion (e.g., no subcategories exist).
    /// </summary>
    /// <param name="category">The category to remove.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task DeleteCategoryAsync(ProductCategory category, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new subcategory to the repository.
    /// </summary>
    /// <param name="subcategory">The subcategory to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task AddSubcategoryAsync(ProductSubcategory subcategory, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing subcategory in the repository.
    /// </summary>
    /// <param name="subcategory">The subcategory to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task UpdateSubcategoryAsync(ProductSubcategory subcategory, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a subcategory from the repository.
    /// Note: Should validate business rules before deletion (e.g., no products exist).
    /// </summary>
    /// <param name="subcategory">The subcategory to remove.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task DeleteSubcategoryAsync(ProductSubcategory subcategory, CancellationToken cancellationToken = default);
}
