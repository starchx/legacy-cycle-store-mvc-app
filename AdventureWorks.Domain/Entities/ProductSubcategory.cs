using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Entities;

public class ProductSubcategory : BaseEntity
{
    public int ProductCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public ProductCategory? Category { get; set; }
}
