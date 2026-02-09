namespace AdventureWorks.Application.Features.ProductSubcategories.Queries.Common;

public class ProductSubcategoryDetailDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public int ProductCategoryId { get; set; }
    
    public string? ProductCategoryName { get; set; }
}
