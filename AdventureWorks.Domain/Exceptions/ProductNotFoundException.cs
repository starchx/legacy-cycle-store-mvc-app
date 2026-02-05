namespace AdventureWorks.Domain.Exceptions;

public class ProductNotFoundException : Exception
{
    public ProductNotFoundException()
        : base()
    {
    }

    public ProductNotFoundException(string message)
        : base(message)
    {
    }

    public ProductNotFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public ProductNotFoundException(int productId)
        : base($"Product with ID \"{productId}\" was not found.")
    {
    }

    public ProductNotFoundException(string name, object key)
        : base($"Product \"{name}\" ({key}) was not found.")
    {
    }
}
