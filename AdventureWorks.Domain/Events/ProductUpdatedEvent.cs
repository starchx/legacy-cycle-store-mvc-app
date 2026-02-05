using AdventureWorks.Domain.Common;

namespace AdventureWorks.Domain.Events;

public class ProductUpdatedEvent : IDomainEvent
{
    public ProductUpdatedEvent(int productId)
    {
        ProductId = productId;
        OccurredOn = DateTime.UtcNow;
    }

    public int ProductId { get; }
    public DateTime OccurredOn { get; }
}
