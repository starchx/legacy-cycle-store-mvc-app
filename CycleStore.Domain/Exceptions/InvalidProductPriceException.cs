namespace CycleStore.Domain.Exceptions;

/// <summary>
/// Exception thrown when product pricing violates business rules.
/// This occurs when:
/// - Price is negative or zero
/// - List price is less than standard cost plus minimum markup
/// - Price exceeds maximum allowed values
/// - Discount exceeds maximum allowed percentage
/// </summary>
public sealed class InvalidProductPriceException : DomainException
{
    /// <summary>
    /// Gets the standard cost that was attempted.
    /// </summary>
    public decimal? StandardCost { get; }

    /// <summary>
    /// Gets the list price that was attempted.
    /// </summary>
    public decimal? ListPrice { get; }

    /// <summary>
    /// Gets the product ID associated with this price violation (if applicable).
    /// </summary>
    public int? ProductId { get; }

    /// <summary>
    /// Initializes a new instance of the InvalidProductPriceException class.
    /// </summary>
    /// <param name="message">The error message explaining the price violation.</param>
    public InvalidProductPriceException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the InvalidProductPriceException class with price details.
    /// </summary>
    /// <param name="standardCost">The standard cost that violated the rule.</param>
    /// <param name="listPrice">The list price that violated the rule.</param>
    /// <param name="message">The error message explaining the price violation.</param>
    public InvalidProductPriceException(decimal standardCost, decimal listPrice, string message)
        : base(message)
    {
        StandardCost = standardCost;
        ListPrice = listPrice;
    }

    /// <summary>
    /// Initializes a new instance of the InvalidProductPriceException class with product context.
    /// </summary>
    /// <param name="productId">The ID of the product.</param>
    /// <param name="standardCost">The standard cost that violated the rule.</param>
    /// <param name="listPrice">The list price that violated the rule.</param>
    /// <param name="message">The error message explaining the price violation.</param>
    public InvalidProductPriceException(int productId, decimal standardCost, decimal listPrice, string message)
        : base($"Product ID {productId}: {message}")
    {
        ProductId = productId;
        StandardCost = standardCost;
        ListPrice = listPrice;
    }

    /// <summary>
    /// Initializes a new instance of the InvalidProductPriceException class with inner exception.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public InvalidProductPriceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Creates an exception for when list price is too low relative to standard cost.
    /// </summary>
    public static InvalidProductPriceException ListPriceTooLow(decimal standardCost, decimal listPrice, decimal minimumMarkup)
    {
        var minimumListPrice = standardCost * (1 + minimumMarkup);
        return new InvalidProductPriceException(
            standardCost,
            listPrice,
            $"List price ({listPrice:C}) must be at least {minimumListPrice:C} " +
            $"(standard cost {standardCost:C} plus {minimumMarkup:P0} markup).");
    }

    /// <summary>
    /// Creates an exception for when price is negative or zero.
    /// </summary>
    public static InvalidProductPriceException PriceMustBePositive(string priceType)
    {
        return new InvalidProductPriceException($"{priceType} must be greater than zero.");
    }

    /// <summary>
    /// Creates an exception for when price exceeds maximum allowed.
    /// </summary>
    public static InvalidProductPriceException PriceExceedsMaximum(string priceType, decimal price, decimal maximum)
    {
        return new InvalidProductPriceException($"{priceType} ({price:C}) cannot exceed {maximum:C}.");
    }
}
