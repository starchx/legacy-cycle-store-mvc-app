namespace AdventureWorks.Domain.Exceptions;

public class InvalidCategoryException : Exception
{
    public InvalidCategoryException()
        : base()
    {
    }

    public InvalidCategoryException(string message)
        : base(message)
    {
    }

    public InvalidCategoryException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public InvalidCategoryException(string name, object key)
        : base($"Category \"{name}\" ({key}) is invalid.")
    {
    }
}
