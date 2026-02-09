using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Entities;

public class ProductCategory : BaseAuditableEntity
{
    public ProductCategory()
    {
        ProductSubcategories = new List<ProductSubcategory>();
    }

    public string Name { get; set; } = string.Empty;
    
    public ICollection<ProductSubcategory> ProductSubcategories { get; private set; }
}
