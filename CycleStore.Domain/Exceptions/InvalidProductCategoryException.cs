namespace CycleStore.Domain.Exceptions;

/// <summary>
/// Exception thrown when a product category operation violates business rules.
/// This occurs when:
/// - Category name is empty, too long, or not unique
/// - Attempting to delete a category with subcategories (if not allowed by business rules)
/// - Attempting to delete a subcategory with products (if not allowed by business rules)
/// - Invalid category or subcategory ID references
/// </summary>
public sealed class InvalidProductCategoryException : DomainException
{
    /// <summary>
    /// Gets the category ID associated with this violation (if applicable).
    /// </summary>
    public int? CategoryId { get; internal set; }

    /// <summary>
    /// Gets the subcategory ID associated with this violation (if applicable).
    /// </summary>
    public int? SubcategoryId { get; internal set; }

    /// <summary>
    /// Gets the category or subcategory name associated with this violation (if applicable).
    /// </summary>
    public string? Name { get; internal set; }

    /// <summary>
    /// Initializes a new instance of the InvalidProductCategoryException class.
    /// </summary>
    /// <param name="message">The error message explaining the category violation.</param>
    public InvalidProductCategoryException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the InvalidProductCategoryException class with category context.
    /// </summary>
    /// <param name="categoryId">The ID of the category.</param>
    /// <param name="message">The error message explaining the category violation.</param>
    public InvalidProductCategoryException(int categoryId, string message)
        : base($"Category ID {categoryId}: {message}")
    {
        CategoryId = categoryId;
    }

    /// <summary>
    /// Initializes a new instance of the InvalidProductCategoryException class with subcategory context.
    /// </summary>
    /// <param name="categoryId">The ID of the category.</param>
    /// <param name="subcategoryId">The ID of the subcategory.</param>
    /// <param name="message">The error message explaining the category violation.</param>
    public InvalidProductCategoryException(int categoryId, int subcategoryId, string message)
        : base($"Category ID {categoryId}, Subcategory ID {subcategoryId}: {message}")
    {
        CategoryId = categoryId;
        SubcategoryId = subcategoryId;
    }

    /// <summary>
    /// Initializes a new instance of the InvalidProductCategoryException class with inner exception.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public InvalidProductCategoryException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Creates an exception for when a category is not found.
    /// </summary>
    public static InvalidProductCategoryException CategoryNotFound(int categoryId)
    {
        return new InvalidProductCategoryException(
            categoryId,
            "Category not found.");
    }

    /// <summary>
    /// Creates an exception for when a subcategory is not found.
    /// </summary>
    public static InvalidProductCategoryException SubcategoryNotFound(int subcategoryId)
    {
        return new InvalidProductCategoryException(
            $"Subcategory with ID {subcategoryId} not found.");
    }

    /// <summary>
    /// Creates an exception for when attempting to delete a category with subcategories.
    /// </summary>
    public static InvalidProductCategoryException CannotDeleteCategoryWithSubcategories(int categoryId, string categoryName, int subcategoryCount)
    {
        var exception = new InvalidProductCategoryException(
            categoryId,
            $"Cannot delete category '{categoryName}' because it contains {subcategoryCount} subcategory(ies). " +
            "Remove or reassign all subcategories before deleting the category.");
        exception.Name = categoryName;
        return exception;
    }

    /// <summary>
    /// Creates an exception for when attempting to delete a subcategory with products.
    /// </summary>
    public static InvalidProductCategoryException CannotDeleteSubcategoryWithProducts(int subcategoryId, string subcategoryName, int productCount)
    {
        var exception = new InvalidProductCategoryException(
            $"Cannot delete subcategory '{subcategoryName}' (ID: {subcategoryId}) because it contains {productCount} product(s). " +
            "Remove or reassign all products before deleting the subcategory.");
        exception.SubcategoryId = subcategoryId;
        exception.Name = subcategoryName;
        return exception;
    }

    /// <summary>
    /// Creates an exception for when a category name is not unique.
    /// </summary>
    public static InvalidProductCategoryException CategoryNameNotUnique(string categoryName)
    {
        var exception = new InvalidProductCategoryException(
            $"Category name '{categoryName}' is already in use. Category names must be unique.");
        exception.Name = categoryName;
        return exception;
    }

    /// <summary>
    /// Creates an exception for when a subcategory name is not unique within a category.
    /// </summary>
    public static InvalidProductCategoryException SubcategoryNameNotUnique(int categoryId, string subcategoryName)
    {
        var exception = new InvalidProductCategoryException(
            categoryId,
            $"Subcategory name '{subcategoryName}' is already in use within this category. " +
            "Subcategory names must be unique within their parent category.");
        exception.Name = subcategoryName;
        return exception;
    }
}
