namespace AdventureWorks.Domain.Exceptions;

public class InvalidProductException : Exception
{
    public InvalidProductException()
        : base()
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

    public InvalidProductException(string name, object key)
        : base($"Product \"{name}\" ({key}) is invalid.")
    {
    }
}
