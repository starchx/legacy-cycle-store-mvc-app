using AdventureWorks.Domain.Common;
using AdventureWorks.Domain.Events;

namespace AdventureWorks.Domain.Entities;

public class ProductCategory : BaseAuditableEntity
{
    public string Name { get; private set; } = string.Empty;

    // Navigation properties
    private readonly List<ProductSubcategory> _productSubcategories = new();
    public IReadOnlyCollection<ProductSubcategory> ProductSubcategories => _productSubcategories.AsReadOnly();

    // Constructor for EF Core
    private ProductCategory()
    {
    }

    // Factory method for creating new categories
    public static ProductCategory Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Category name cannot be empty", nameof(name));
        }

        var category = new ProductCategory
        {
            Name = name,
            RowGuid = Guid.NewGuid(),
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow
        };

        category.AddDomainEvent(new ProductCategoryCreatedEvent(category));

        return category;
    }

    // Domain methods
    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException("Category name cannot be empty", nameof(newName));
        }

        Name = newName;
        ModifiedDate = DateTime.UtcNow;
    }

    public void AddSubcategory(ProductSubcategory subcategory)
    {
        if (subcategory == null)
        {
            throw new ArgumentNullException(nameof(subcategory));
        }

        if (!_productSubcategories.Contains(subcategory))
        {
            _productSubcategories.Add(subcategory);
            ModifiedDate = DateTime.UtcNow;
        }
    }
}
