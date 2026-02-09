namespace AdventureWorks.Domain.Exceptions;

public class InvalidProductDataException : Exception
{
    public InvalidProductDataException()
        : base("Invalid product data")
    {
    }

    public InvalidProductDataException(string message)
        : base(message)
    {
    }

    public InvalidProductDataException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public InvalidProductDataException(string propertyName, string value)
        : base($"Invalid value '{value}' for property '{propertyName}'")
    {
        PropertyName = propertyName;
        Value = value;
    }

    public string? PropertyName { get; }
    public string? Value { get; }
}
