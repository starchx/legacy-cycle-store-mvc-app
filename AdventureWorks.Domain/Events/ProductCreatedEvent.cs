using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Events;

public class ProductCreatedEvent : IDomainEvent
{
    public ProductCreatedEvent(int productId, string name)
    {
        ProductId = productId;
        Name = name;
        OccurredOn = DateTime.UtcNow;
    }

    public int ProductId { get; }
    public string Name { get; }
    public DateTime OccurredOn { get; }
}
