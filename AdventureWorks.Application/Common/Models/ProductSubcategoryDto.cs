namespace AdventureWorks.Application.Common.Models;

public class ProductSubcategoryDto
{
    public int Id { get; set; }
    public int ProductCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid RowGuid { get; set; }
    public DateTime ModifiedDate { get; set; }
}
