using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Entities;

public class ProductCategory : BaseEntity
{
    public ProductCategory()
    {
        Subcategories = new List<ProductSubcategory>();
    }

    public string Name { get; set; } = string.Empty;
    
    public ICollection<ProductSubcategory> Subcategories { get; private set; }
}
