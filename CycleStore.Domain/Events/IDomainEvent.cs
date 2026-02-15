namespace CycleStore.Domain.Events;

/// <summary>
/// Marker interface for domain events.
/// Domain events represent something that has happened in the domain that domain experts care about.
/// They are used to implement event-driven architecture and maintain loose coupling between aggregates.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Gets the date and time when this event occurred.
    /// </summary>
    DateTime OccurredOn { get; }
}
