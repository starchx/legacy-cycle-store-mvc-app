namespace CycleStore.Domain.Events;

/// <summary>
/// Domain event raised when a new product is created.
/// This event can trigger various side effects such as:
/// - Sending notifications to inventory management
/// - Creating initial inventory records
/// - Updating search indexes
/// - Publishing to external systems
/// </summary>
public sealed class ProductCreatedEvent : IDomainEvent
{
    /// <summary>
    /// Gets the ID of the newly created product.
    /// </summary>
    public int ProductId { get; }

    /// <summary>
    /// Gets the name of the newly created product.
    /// </summary>
    public string ProductName { get; }

    /// <summary>
    /// Gets the product number of the newly created product.
    /// </summary>
    public string ProductNumber { get; }

    /// <summary>
    /// Gets the date and time when this event occurred.
    /// </summary>
    public DateTime OccurredOn { get; }

    /// <summary>
    /// Initializes a new instance of the ProductCreatedEvent.
    /// </summary>
    public ProductCreatedEvent(int productId, string productName, string productNumber)
    {
        ProductId = productId;
        ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
        ProductNumber = productNumber ?? throw new ArgumentNullException(nameof(productNumber));
        OccurredOn = DateTime.UtcNow;
    }

    public override string ToString()
    {
        return $"Product Created: {ProductName} ({ProductNumber}) [ID: {ProductId}] at {OccurredOn:yyyy-MM-dd HH:mm:ss}";
    }
}
