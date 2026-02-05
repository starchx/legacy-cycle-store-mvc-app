namespace AdventureWorks.Application.Common.Models;

public class ProductSubcategoryDto
{
    public int Id { get; set; }
    public int ProductCategoryID { get; set; }
    public string Name { get; set; } = string.Empty;
}
