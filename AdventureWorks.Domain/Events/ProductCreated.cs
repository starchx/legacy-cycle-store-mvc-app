namespace AdventureWorks.Domain.Events;

public record ProductCreated(int ProductId, string ProductName, DateTime CreatedAt);
