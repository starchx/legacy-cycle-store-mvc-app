namespace CycleStore.Application.Common.Interfaces;

/// <summary>
/// Interface for distributed caching operations.
/// Provides a high-level abstraction over IDistributedCache for storing and retrieving cached data.
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Gets a cached value by key and deserializes it to the specified type.
    /// </summary>
    /// <typeparam name="T">The type to deserialize the cached value to.</typeparam>
    /// <param name="key">The cache key.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cached value or null if not found.</returns>
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Sets a value in the cache with the specified key and expiration time.
    /// </summary>
    /// <typeparam name="T">The type of the value to cache.</typeparam>
    /// <param name="key">The cache key.</param>
    /// <param name="value">The value to cache.</param>
    /// <param name="absoluteExpiration">The absolute expiration time.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SetAsync<T>(string key, T value, TimeSpan absoluteExpiration, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Sets a value in the cache with the specified key and sliding expiration time.
    /// </summary>
    /// <typeparam name="T">The type of the value to cache.</typeparam>
    /// <param name="key">The cache key.</param>
    /// <param name="value">The value to cache.</param>
    /// <param name="slidingExpiration">The sliding expiration time.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SetWithSlidingExpirationAsync<T>(string key, T value, TimeSpan slidingExpiration, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Removes a cached value by key.
    /// </summary>
    /// <param name="key">The cache key.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets or adds a value to the cache. If the value exists in cache, it is returned.
    /// Otherwise, the factory function is executed and its result is cached and returned.
    /// </summary>
    /// <typeparam name="T">The type of the value to cache.</typeparam>
    /// <param name="key">The cache key.</param>
    /// <param name="factory">The factory function to create the value if not in cache.</param>
    /// <param name="absoluteExpiration">The absolute expiration time.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cached or newly created value.</returns>
    Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, TimeSpan absoluteExpiration, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Removes all cache entries that start with the specified prefix.
    /// Note: This operation may not be supported by all cache providers.
    /// </summary>
    /// <param name="prefix">The key prefix.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default);
}
