namespace AdventureWorks.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
