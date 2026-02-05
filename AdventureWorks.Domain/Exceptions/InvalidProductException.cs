namespace AdventureWorks.Domain.Exceptions;

public class InvalidProductException : Exception
{
    public InvalidProductException()
        : base("The product data is invalid.")
    {
    }

    public InvalidProductException(string message)
        : base(message)
    {
    }

    public InvalidProductException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
