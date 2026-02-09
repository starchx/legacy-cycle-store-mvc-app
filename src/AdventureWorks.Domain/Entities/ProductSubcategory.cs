using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Entities;

public class ProductSubcategory : BaseAuditableEntity
{
    public int ProductCategoryId { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public ProductCategory? ProductCategory { get; set; }
    
    public ICollection<Product> Products { get; private set; } = new List<Product>();
}
