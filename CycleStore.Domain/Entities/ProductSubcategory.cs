using CycleStore.Domain.Constants;

namespace CycleStore.Domain.Entities;

/// <summary>
/// Represents a product subcategory in the domain model.
/// A subcategory belongs to a single category and can contain multiple products.
/// Business Rules:
/// - Subcategory name must be unique within its parent category
/// - Subcategory must belong to a valid category
/// - Subcategories cannot be deleted if they have active products (based on business rules)
/// - Subcategory name cannot be empty and must meet length constraints
/// </summary>
public sealed class ProductSubcategory : BaseEntity<int>
{
    private readonly List<int> _productIds = new();

    /// <summary>
    /// Gets the name of the product subcategory.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the ID of the parent product category.
    /// </summary>
    public int ProductCategoryId { get; private set; }

    /// <summary>
    /// Gets the collection of product IDs belonging to this subcategory.
    /// Returns a read-only view to protect the aggregate boundary.
    /// </summary>
    public IReadOnlyCollection<int> ProductIds => _productIds.AsReadOnly();

    /// <summary>
    /// Private parameterless constructor for EF Core and serialization.
    /// </summary>
    private ProductSubcategory()
    {
        Name = string.Empty;
    }

    /// <summary>
    /// Private constructor to enforce invariants.
    /// </summary>
    private ProductSubcategory(int id, string name, int productCategoryId) : this()
    {
        Id = id;
        Name = name;
        ProductCategoryId = productCategoryId;
    }

    /// <summary>
    /// Creates a new ProductSubcategory with validation.
    /// </summary>
    /// <param name="id">The unique identifier for the subcategory</param>
    /// <param name="name">The subcategory name (required, unique within category)</param>
    /// <param name="productCategoryId">The parent category ID (required, must be valid)</param>
    /// <returns>A new ProductSubcategory instance</returns>
    /// <exception cref="ArgumentException">Thrown when validation fails</exception>
    public static ProductSubcategory Create(int id, string name, int productCategoryId)
    {
        ValidateName(name);
        ValidateCategoryId(productCategoryId);

        var subcategory = new ProductSubcategory(id, name, productCategoryId);
        return subcategory;
    }

    /// <summary>
    /// Updates the subcategory name with validation.
    /// </summary>
    /// <param name="newName">The new subcategory name</param>
    /// <exception cref="ArgumentException">Thrown when name is invalid</exception>
    public void UpdateName(string newName)
    {
        ValidateName(newName);

        if (Name != newName)
        {
            Name = newName;
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Changes the parent category of this subcategory.
    /// This should be used carefully as it affects the category hierarchy.
    /// </summary>
    /// <param name="newCategoryId">The new parent category ID</param>
    /// <exception cref="ArgumentException">Thrown when category ID is invalid</exception>
    public void ChangeCategory(int newCategoryId)
    {
        ValidateCategoryId(newCategoryId);

        if (ProductCategoryId != newCategoryId)
        {
            ProductCategoryId = newCategoryId;
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Adds a product ID to this subcategory's collection.
    /// This maintains the aggregate relationship without direct object references.
    /// </summary>
    /// <param name="productId">The product ID to add</param>
    public void AddProduct(int productId)
    {
        if (productId <= 0)
        {
            throw new ArgumentException("Product ID must be positive.", nameof(productId));
        }

        if (!_productIds.Contains(productId))
        {
            _productIds.Add(productId);
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Removes a product ID from this subcategory's collection.
    /// </summary>
    /// <param name="productId">The product ID to remove</param>
    public void RemoveProduct(int productId)
    {
        if (_productIds.Remove(productId))
        {
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Checks if this subcategory can be deleted based on business rules.
    /// </summary>
    /// <returns>True if the subcategory can be deleted, false otherwise</returns>
    public bool CanBeDeleted()
    {
        // Business rule: Subcategories with products cannot be deleted
        if (BusinessRuleConstants.Subcategory.AllowDeleteWithProducts)
        {
            return true;
        }

        return _productIds.Count == 0;
    }

    /// <summary>
    /// Gets the number of products in this subcategory.
    /// </summary>
    public int ProductCount => _productIds.Count;

    /// <summary>
    /// Validates the subcategory name according to business rules.
    /// </summary>
    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Subcategory name cannot be empty.", nameof(name));
        }

        name = name.Trim();

        if (name.Length < ValidationConstants.Subcategory.MinNameLength)
        {
            throw new ArgumentException(
                $"Subcategory name must be at least {ValidationConstants.Subcategory.MinNameLength} character(s).",
                nameof(name));
        }

        if (name.Length > ValidationConstants.Subcategory.MaxNameLength)
        {
            throw new ArgumentException(
                $"Subcategory name cannot exceed {ValidationConstants.Subcategory.MaxNameLength} characters.",
                nameof(name));
        }
    }

    /// <summary>
    /// Validates the category ID.
    /// </summary>
    private static void ValidateCategoryId(int categoryId)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentException("Category ID must be positive.", nameof(categoryId));
        }
    }

    /// <summary>
    /// Returns a string representation of the subcategory.
    /// </summary>
    public override string ToString()
    {
        return $"Subcategory: {Name} (ID: {Id}, Category ID: {ProductCategoryId}, Products: {ProductCount})";
    }
}
