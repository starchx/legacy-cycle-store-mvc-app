namespace AdventureWorks.Domain.Entities;

public class ProductCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    // Navigation property - but kept simple for domain layer
    private readonly List<ProductSubcategory> _productSubcategories = new();
    public IReadOnlyCollection<ProductSubcategory> ProductSubcategories => _productSubcategories.AsReadOnly();

    public void AddSubcategory(ProductSubcategory subcategory)
    {
        if (subcategory == null)
            throw new ArgumentNullException(nameof(subcategory));

        if (!_productSubcategories.Contains(subcategory))
        {
            _productSubcategories.Add(subcategory);
        }
    }

    public void RemoveSubcategory(ProductSubcategory subcategory)
    {
        if (subcategory == null)
            throw new ArgumentNullException(nameof(subcategory));

        _productSubcategories.Remove(subcategory);
    }
}
