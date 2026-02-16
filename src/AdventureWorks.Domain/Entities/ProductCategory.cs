using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Entities;

public class ProductCategory : BaseAuditableEntity
{
    public string Name { get; private set; } = null!;

    public ProductCategory()
    {
    }

    public ProductCategory(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or empty", nameof(name));
        }

        Name = name;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or empty", nameof(name));
        }

        Name = name;
    }
}
