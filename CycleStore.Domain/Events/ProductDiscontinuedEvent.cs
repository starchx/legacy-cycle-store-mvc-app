namespace CycleStore.Domain.Events;

/// <summary>
/// Domain event raised when a product is discontinued.
/// This event can trigger various side effects such as:
/// - Notifying sales and inventory teams
/// - Removing product from active catalogs
/// - Triggering clearance sales
/// - Updating website and marketing materials
/// - Stopping production orders
/// - Creating product replacement recommendations
/// </summary>
public sealed class ProductDiscontinuedEvent : IDomainEvent
{
    /// <summary>
    /// Gets the ID of the discontinued product.
    /// </summary>
    public int ProductId { get; }

    /// <summary>
    /// Gets the name of the discontinued product.
    /// </summary>
    public string ProductName { get; }

    /// <summary>
    /// Gets the date when the product was discontinued.
    /// </summary>
    public DateTime DiscontinuedDate { get; }

    /// <summary>
    /// Gets the date and time when this event occurred.
    /// </summary>
    public DateTime OccurredOn { get; }

    /// <summary>
    /// Initializes a new instance of the ProductDiscontinuedEvent.
    /// </summary>
    public ProductDiscontinuedEvent(int productId, string productName, DateTime discontinuedDate)
    {
        ProductId = productId;
        ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
        DiscontinuedDate = discontinuedDate;
        OccurredOn = DateTime.UtcNow;
    }

    public override string ToString()
    {
        return $"Product Discontinued: {ProductName} [ID: {ProductId}] on {DiscontinuedDate:yyyy-MM-dd} " +
               $"(Event occurred at {OccurredOn:yyyy-MM-dd HH:mm:ss})";
    }
}
