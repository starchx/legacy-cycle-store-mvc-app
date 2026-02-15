using CycleStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CycleStore.Infrastructure.Data.Interceptors;

/// <summary>
/// EF Core interceptor that automatically sets audit fields (CreatedDate and ModifiedDate)
/// on entities that inherit from BaseEntity before saving changes to the database.
/// This ensures consistent audit tracking across all entities without manual intervention.
/// </summary>
public class AuditableEntityInterceptor : SaveChangesInterceptor
{
    /// <summary>
    /// Intercepts the SaveChanges operation to update audit fields on entities.
    /// </summary>
    /// <param name="eventData">The event data for the save operation.</param>
    /// <param name="result">The result of the save operation.</param>
    /// <returns>The intercepted result.</returns>
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        UpdateAuditFields(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <summary>
    /// Intercepts the SaveChangesAsync operation to update audit fields on entities.
    /// </summary>
    /// <param name="eventData">The event data for the save operation.</param>
    /// <param name="result">The result of the save operation.</param>
    /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        UpdateAuditFields(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    /// <summary>
    /// Updates the audit fields (CreatedDate and ModifiedDate) on tracked entities.
    /// </summary>
    /// <param name="context">The database context.</param>
    private void UpdateAuditFields(DbContext? context)
    {
        if (context == null)
            return;

        var utcNow = DateTime.UtcNow;

        // Get all entities that are being tracked by EF Core
        var entries = context.ChangeTracker.Entries<BaseEntity<int>>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    // Set both CreatedDate and ModifiedDate for new entities
                    SetPropertyValue(entry.Entity, nameof(BaseEntity<int>.CreatedDate), utcNow);
                    SetPropertyValue(entry.Entity, nameof(BaseEntity<int>.ModifiedDate), utcNow);
                    break;

                case EntityState.Modified:
                    // Only update ModifiedDate for existing entities
                    SetPropertyValue(entry.Entity, nameof(BaseEntity<int>.ModifiedDate), utcNow);
                    // Ensure CreatedDate is not modified
                    entry.Property(nameof(BaseEntity<int>.CreatedDate)).IsModified = false;
                    break;

                case EntityState.Deleted:
                case EntityState.Detached:
                case EntityState.Unchanged:
                default:
                    // No audit field updates needed for these states
                    break;
            }
        }
    }

    /// <summary>
    /// Sets a property value on an entity using reflection.
    /// This allows us to set protected properties on BaseEntity.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    /// <param name="propertyName">The name of the property to set.</param>
    /// <param name="value">The value to set.</param>
    private static void SetPropertyValue(object entity, string propertyName, object value)
    {
        var property = entity.GetType()
            .GetProperty(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        if (property != null && property.CanWrite)
        {
            property.SetValue(entity, value);
        }
    }
}
