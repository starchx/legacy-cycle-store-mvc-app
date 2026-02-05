namespace AdventureWorks.Domain.Exceptions;

public class ProductNotFoundException : Exception
{
    public ProductNotFoundException()
        : base("The specified product was not found.")
    {
    }

    public ProductNotFoundException(int productId)
        : base($"Product with ID {productId} was not found.")
    {
        ProductId = productId;
    }

    public ProductNotFoundException(string productName)
        : base($"Product with name '{productName}' was not found.")
    {
        ProductName = productName;
    }

    public ProductNotFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public int? ProductId { get; }
    public string? ProductName { get; }
}
