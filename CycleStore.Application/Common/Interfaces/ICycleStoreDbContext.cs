namespace CycleStore.Application.Common.Interfaces;

/// <summary>
/// Extends IApplicationDbContext with save operations.
/// This is the primary interface used by command handlers.
/// </summary>
public interface ICycleStoreDbContext : IApplicationDbContext
{
    /// <summary>
    /// Saves all changes made in this context to the database.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The number of state entries written to the database</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
