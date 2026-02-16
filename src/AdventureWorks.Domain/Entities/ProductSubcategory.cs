using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Entities;

public class ProductSubcategory : BaseAuditableEntity
{
    public int ProductCategoryID { get; private set; }
    
    public string Name { get; private set; } = null!;

    public ProductSubcategory()
    {
    }

    public ProductSubcategory(int productCategoryId, string name)
    {
        if (productCategoryId <= 0)
        {
            throw new ArgumentException("ProductCategoryID must be greater than 0", nameof(productCategoryId));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or empty", nameof(name));
        }

        ProductCategoryID = productCategoryId;
        Name = name;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or empty", nameof(name));
        }

        Name = name;
    }
}
