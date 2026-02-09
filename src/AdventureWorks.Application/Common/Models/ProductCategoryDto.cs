namespace AdventureWorks.Application.Common.Models;

public class ProductCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid RowGuid { get; set; }
    public DateTime ModifiedDate { get; set; }
}
