namespace CycleStore.Application.Common.Models;

/// <summary>
/// Data Transfer Object for ProductSubcategory entity.
/// </summary>
public class SubcategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ProductCategoryId { get; set; }
    public string? ProductCategoryName { get; set; }
    public int ProductCount { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}
