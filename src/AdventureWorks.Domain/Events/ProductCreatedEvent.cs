using AdventureWorks.Domain.Common;
using AdventureWorks.Domain.Entities;

namespace AdventureWorks.Domain.Events;

public class ProductCreatedEvent : BaseEvent
{
    public ProductCreatedEvent(Product product)
    {
        Product = product;
    }

    public Product Product { get; }
}
