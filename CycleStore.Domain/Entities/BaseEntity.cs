namespace CycleStore.Domain.Entities;

/// <summary>
/// Base class for all domain entities providing common properties.
/// Implements value equality for entity IDs and provides audit tracking.
/// </summary>
/// <typeparam name="TId">The type of the entity's identifier</typeparam>
public abstract class BaseEntity<TId> where TId : IEquatable<TId>
{
    /// <summary>
    /// Gets the unique identifier for this entity.
    /// </summary>
    public TId Id { get; protected set; } = default!;

    /// <summary>
    /// Gets the date and time when this entity was created.
    /// </summary>
    public DateTime CreatedDate { get; protected set; }

    /// <summary>
    /// Gets the date and time when this entity was last modified.
    /// </summary>
    public DateTime ModifiedDate { get; protected set; }

    /// <summary>
    /// Gets the globally unique identifier used for replication and synchronization.
    /// </summary>
    public Guid RowGuid { get; protected set; }

    /// <summary>
    /// Protected constructor for entity framework and derived classes.
    /// </summary>
    protected BaseEntity()
    {
        RowGuid = Guid.NewGuid();
        CreatedDate = DateTime.UtcNow;
        ModifiedDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the ModifiedDate to the current UTC time.
    /// Should be called whenever the entity is modified.
    /// </summary>
    protected void UpdateModifiedDate()
    {
        ModifiedDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Determines whether two entities are equal based on their IDs.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is not BaseEntity<TId> other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        if (Id.Equals(default(TId)) || other.Id.Equals(default(TId)))
            return false;

        return Id.Equals(other.Id);
    }

    /// <summary>
    /// Gets the hash code based on the entity's ID.
    /// </summary>
    public override int GetHashCode()
    {
        return (GetType().ToString() + Id).GetHashCode();
    }

    /// <summary>
    /// Equality operator overload.
    /// </summary>
    public static bool operator ==(BaseEntity<TId>? left, BaseEntity<TId>? right)
    {
        if (left is null && right is null)
            return true;

        if (left is null || right is null)
            return false;

        return left.Equals(right);
    }

    /// <summary>
    /// Inequality operator overload.
    /// </summary>
    public static bool operator !=(BaseEntity<TId>? left, BaseEntity<TId>? right)
    {
        return !(left == right);
    }
}
