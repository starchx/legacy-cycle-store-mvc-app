using CycleStore.Domain.Constants;

namespace CycleStore.Domain.Entities;

/// <summary>
/// Represents a product category in the domain model.
/// A category is an aggregate root that groups related product subcategories.
/// Business Rules:
/// - Category name must be unique across all categories
/// - Category name cannot be empty and must meet length constraints
/// - Categories cannot be deleted if they have active subcategories (based on business rules)
/// </summary>
public sealed class ProductCategory : BaseEntity<int>
{
    private readonly List<int> _subcategoryIds = new();

    /// <summary>
    /// Gets the name of the product category.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the collection of subcategory IDs belonging to this category.
    /// Returns a read-only view to protect the aggregate boundary.
    /// </summary>
    public IReadOnlyCollection<int> SubcategoryIds => _subcategoryIds.AsReadOnly();

    /// <summary>
    /// Private parameterless constructor for EF Core and serialization.
    /// </summary>
    private ProductCategory()
    {
        Name = string.Empty;
    }

    /// <summary>
    /// Private constructor to enforce invariants.
    /// </summary>
    private ProductCategory(int id, string name) : this()
    {
        Id = id;
        Name = name;
    }

    /// <summary>
    /// Creates a new ProductCategory with validation.
    /// </summary>
    /// <param name="id">The unique identifier for the category</param>
    /// <param name="name">The category name (required, unique)</param>
    /// <returns>A new ProductCategory instance</returns>
    /// <exception cref="ArgumentException">Thrown when validation fails</exception>
    public static ProductCategory Create(int id, string name)
    {
        ValidateName(name);

        var category = new ProductCategory(id, name);
        return category;
    }

    /// <summary>
    /// Updates the category name with validation.
    /// </summary>
    /// <param name="newName">The new category name</param>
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
    /// Adds a subcategory ID to this category's collection.
    /// This maintains the aggregate relationship without direct object references.
    /// </summary>
    /// <param name="subcategoryId">The subcategory ID to add</param>
    public void AddSubcategory(int subcategoryId)
    {
        if (subcategoryId <= 0)
        {
            throw new ArgumentException("Subcategory ID must be positive.", nameof(subcategoryId));
        }

        if (!_subcategoryIds.Contains(subcategoryId))
        {
            _subcategoryIds.Add(subcategoryId);
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Removes a subcategory ID from this category's collection.
    /// </summary>
    /// <param name="subcategoryId">The subcategory ID to remove</param>
    public void RemoveSubcategory(int subcategoryId)
    {
        if (_subcategoryIds.Remove(subcategoryId))
        {
            UpdateModifiedDate();
        }
    }

    /// <summary>
    /// Checks if this category can be deleted based on business rules.
    /// </summary>
    /// <returns>True if the category can be deleted, false otherwise</returns>
    public bool CanBeDeleted()
    {
        // Business rule: Categories with subcategories cannot be deleted
        if (BusinessRuleConstants.Category.AllowDeleteWithSubcategories)
        {
            return true;
        }

        return _subcategoryIds.Count == 0;
    }

    /// <summary>
    /// Gets the number of subcategories in this category.
    /// </summary>
    public int SubcategoryCount => _subcategoryIds.Count;

    /// <summary>
    /// Validates the category name according to business rules.
    /// </summary>
    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Category name cannot be empty.", nameof(name));
        }

        name = name.Trim();

        if (name.Length < ValidationConstants.Category.MinNameLength)
        {
            throw new ArgumentException(
                $"Category name must be at least {ValidationConstants.Category.MinNameLength} character(s).",
                nameof(name));
        }

        if (name.Length > ValidationConstants.Category.MaxNameLength)
        {
            throw new ArgumentException(
                $"Category name cannot exceed {ValidationConstants.Category.MaxNameLength} characters.",
                nameof(name));
        }
    }

    /// <summary>
    /// Returns a string representation of the category.
    /// </summary>
    public override string ToString()
    {
        return $"Category: {Name} (ID: {Id}, Subcategories: {SubcategoryCount})";
    }
}
