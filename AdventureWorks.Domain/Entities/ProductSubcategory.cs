namespace AdventureWorks.Domain.Entities;

public class ProductSubcategory : BaseEntity
{
    public int ProductCategoryID { get; set; }
    public string Name { get; set; } = string.Empty;

    // Business rule validation
    public void ValidateName()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Product subcategory name cannot be empty", nameof(Name));

        if (Name.Length > 50)
            throw new ArgumentException("Product subcategory name cannot exceed 50 characters", nameof(Name));
    }
}
