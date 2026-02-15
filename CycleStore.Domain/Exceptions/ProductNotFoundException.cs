namespace CycleStore.Domain.Exceptions;

/// <summary>
/// Exception thrown when a requested product cannot be found.
/// This typically occurs during query or update operations when the product ID doesn't exist.
/// </summary>
public sealed class ProductNotFoundException : DomainException
{
    /// <summary>
    /// Gets the ID of the product that was not found.
    /// </summary>
    public int ProductId { get; }

    /// <summary>
    /// Gets the product number that was not found (if searched by number).
    /// </summary>
    public string? ProductNumber { get; }

    /// <summary>
    /// Initializes a new instance of the ProductNotFoundException class with a product ID.
    /// </summary>
    /// <param name="productId">The ID of the product that was not found.</param>
    public ProductNotFoundException(int productId)
        : base($"Product with ID '{productId}' was not found.")
    {
        ProductId = productId;
    }

    /// <summary>
    /// Initializes a new instance of the ProductNotFoundException class with a product number.
    /// </summary>
    /// <param name="productNumber">The product number that was not found.</param>
    public ProductNotFoundException(string productNumber)
        : base($"Product with number '{productNumber}' was not found.")
    {
        ProductNumber = productNumber;
    }

    /// <summary>
    /// Initializes a new instance of the ProductNotFoundException class with a custom message.
    /// </summary>
    /// <param name="productId">The ID of the product that was not found.</param>
    /// <param name="message">The custom error message.</param>
    public ProductNotFoundException(int productId, string message)
        : base(message)
    {
        ProductId = productId;
    }

    /// <summary>
    /// Initializes a new instance of the ProductNotFoundException class with inner exception.
    /// </summary>
    /// <param name="productId">The ID of the product that was not found.</param>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public ProductNotFoundException(int productId, string message, Exception innerException)
        : base(message, innerException)
    {
        ProductId = productId;
    }
}
