using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Entities;

public class ProductSubcategory : BaseAuditableEntity
{
    public int ProductCategoryID { get; private set; }
    public string Name { get; private set; } = string.Empty;

    // Navigation properties
    public ProductCategory? ProductCategory { get; private set; }

    // Constructor for EF Core
    private ProductSubcategory()
    {
    }

    // Factory method for creating new subcategories
    public static ProductSubcategory Create(int productCategoryId, string name)
    {
        if (productCategoryId <= 0)
        {
            throw new ArgumentException("Product category ID must be positive", nameof(productCategoryId));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Subcategory name cannot be empty", nameof(name));
        }

        var subcategory = new ProductSubcategory
        {
            ProductCategoryID = productCategoryId,
            Name = name,
            RowGuid = Guid.NewGuid(),
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow
        };

        return subcategory;
    }

    // Domain methods
    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException("Subcategory name cannot be empty", nameof(newName));
        }

        Name = newName;
        ModifiedDate = DateTime.UtcNow;
    }
}
