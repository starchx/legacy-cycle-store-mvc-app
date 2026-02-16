namespace AdventureWorks.Application.Common.Models;

public class ProductSubcategoryDto : BaseDto
{
    public int ProductCategoryID { get; set; }
    
    public string Name { get; set; } = null!;
}
