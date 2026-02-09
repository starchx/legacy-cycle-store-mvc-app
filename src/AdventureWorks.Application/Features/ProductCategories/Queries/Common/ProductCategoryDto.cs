namespace AdventureWorks.Application.Features.ProductCategories.Queries.Common;

public class ProductCategoryDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public List<ProductSubcategoryDto> ProductSubcategories { get; set; } = new();
}

public class ProductSubcategoryDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public int ProductCategoryId { get; set; }
}
