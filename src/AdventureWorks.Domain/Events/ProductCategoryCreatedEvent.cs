using AdventureWorks.Domain.Common;
using AdventureWorks.Domain.Entities;

namespace AdventureWorks.Domain.Events;

public class ProductCategoryCreatedEvent : BaseEvent
{
    public ProductCategoryCreatedEvent(ProductCategory category)
    {
        Category = category;
    }

    public ProductCategory Category { get; }
}
