namespace CycleStore.Infrastructure.Exceptions;

/// <summary>
/// Exception thrown when a database connection cannot be established or fails.
/// This exception indicates infrastructure-level issues with database connectivity.
/// </summary>
public class DatabaseConnectionException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DatabaseConnectionException"/> class.
    /// </summary>
    public DatabaseConnectionException()
        : base("Unable to connect to the database.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DatabaseConnectionException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public DatabaseConnectionException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DatabaseConnectionException"/> class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public DatabaseConnectionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Creates a DatabaseConnectionException with a sanitized connection string.
    /// </summary>
    /// <param name="connectionString">The connection string that failed.</param>
    /// <param name="innerException">The underlying exception.</param>
    /// <returns>A new DatabaseConnectionException with sanitized connection string information.</returns>
    public static DatabaseConnectionException FromConnectionString(string connectionString, Exception innerException)
    {
        var message = $"Unable to connect to the database. Connection string: {SanitizeConnectionString(connectionString)}";
        return new DatabaseConnectionException(message, innerException);
    }

    /// <summary>
    /// Sanitizes a connection string by removing sensitive information like passwords.
    /// </summary>
    /// <param name="connectionString">The connection string to sanitize.</param>
    /// <returns>A sanitized version of the connection string.</returns>
    private static string SanitizeConnectionString(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            return "[empty]";

        // Remove password from connection string for security
        var sanitized = System.Text.RegularExpressions.Regex.Replace(
            connectionString,
            @"(Password|Pwd)\s*=\s*[^;]*",
            "$1=***",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        return sanitized;
    }
}
