using AdventureWorks.Domain.Common;
using AdventureWorks.Domain.Entities;

namespace AdventureWorks.Domain.Events;

public class CategoryCreatedEvent : BaseEvent
{
    public CategoryCreatedEvent(ProductCategory category)
    {
        Category = category;
    }

    public ProductCategory Category { get; }
}
