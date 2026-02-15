namespace CycleStore.Domain.Events;

/// <summary>
/// Domain event raised when a product's pricing is changed.
/// This event can trigger various side effects such as:
/// - Updating price history records
/// - Sending notifications to sales teams about price changes
/// - Recalculating promotions and discounts
/// - Updating price comparison services
/// - Triggering pricing analytics
/// </summary>
public sealed class ProductPriceChangedEvent : IDomainEvent
{
    /// <summary>
    /// Gets the ID of the product whose price changed.
    /// </summary>
    public int ProductId { get; }

    /// <summary>
    /// Gets the name of the product.
    /// </summary>
    public string ProductName { get; }

    /// <summary>
    /// Gets the old standard cost.
    /// </summary>
    public decimal OldStandardCost { get; }

    /// <summary>
    /// Gets the old list price.
    /// </summary>
    public decimal OldListPrice { get; }

    /// <summary>
    /// Gets the new standard cost.
    /// </summary>
    public decimal NewStandardCost { get; }

    /// <summary>
    /// Gets the new list price.
    /// </summary>
    public decimal NewListPrice { get; }

    /// <summary>
    /// Gets the date and time when this event occurred.
    /// </summary>
    public DateTime OccurredOn { get; }

    /// <summary>
    /// Gets the change in standard cost.
    /// </summary>
    public decimal StandardCostChange => NewStandardCost - OldStandardCost;

    /// <summary>
    /// Gets the change in list price.
    /// </summary>
    public decimal ListPriceChange => NewListPrice - OldListPrice;

    /// <summary>
    /// Gets the percentage change in list price.
    /// </summary>
    public decimal ListPriceChangePercentage =>
        OldListPrice > 0 ? (ListPriceChange / OldListPrice) * 100 : 0;

    /// <summary>
    /// Initializes a new instance of the ProductPriceChangedEvent.
    /// </summary>
    public ProductPriceChangedEvent(
        int productId,
        string productName,
        decimal oldStandardCost,
        decimal oldListPrice,
        decimal newStandardCost,
        decimal newListPrice)
    {
        ProductId = productId;
        ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
        OldStandardCost = oldStandardCost;
        OldListPrice = oldListPrice;
        NewStandardCost = newStandardCost;
        NewListPrice = newListPrice;
        OccurredOn = DateTime.UtcNow;
    }

    public override string ToString()
    {
        return $"Product Price Changed: {ProductName} [ID: {ProductId}] - " +
               $"List Price: {OldListPrice:C} → {NewListPrice:C} ({ListPriceChangePercentage:+0.00;-0.00}%) " +
               $"at {OccurredOn:yyyy-MM-dd HH:mm:ss}";
    }
}
