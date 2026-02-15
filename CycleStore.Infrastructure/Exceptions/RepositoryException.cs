namespace CycleStore.Infrastructure.Exceptions;

/// <summary>
/// Exception thrown when a repository operation fails.
/// This exception indicates infrastructure-level issues during data access operations.
/// </summary>
public class RepositoryException : Exception
{
    /// <summary>
    /// Gets the name of the entity type involved in the operation.
    /// </summary>
    public string? EntityType { get; }

    /// <summary>
    /// Gets the operation that was being performed when the exception occurred.
    /// </summary>
    public string? Operation { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RepositoryException"/> class.
    /// </summary>
    public RepositoryException()
        : base("A repository operation failed.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RepositoryException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public RepositoryException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RepositoryException"/> class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public RepositoryException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RepositoryException"/> class with entity and operation details.
    /// </summary>
    /// <param name="entityType">The type of entity involved in the operation.</param>
    /// <param name="operation">The operation that failed.</param>
    /// <param name="innerException">The underlying exception.</param>
    public RepositoryException(string entityType, string operation, Exception innerException)
        : base($"Repository operation '{operation}' failed for entity type '{entityType}'.", innerException)
    {
        EntityType = entityType;
        Operation = operation;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RepositoryException"/> class with entity, operation, and entity ID details.
    /// </summary>
    /// <param name="entityType">The type of entity involved in the operation.</param>
    /// <param name="operation">The operation that failed.</param>
    /// <param name="entityId">The ID of the entity involved.</param>
    /// <param name="innerException">The underlying exception.</param>
    public RepositoryException(string entityType, string operation, object entityId, Exception innerException)
        : base($"Repository operation '{operation}' failed for entity type '{entityType}' with ID '{entityId}'.", innerException)
    {
        EntityType = entityType;
        Operation = operation;
    }
}
