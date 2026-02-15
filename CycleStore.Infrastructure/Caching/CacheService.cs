using System.Text.Json;
using CycleStore.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace CycleStore.Infrastructure.Caching;

/// <summary>
/// Implementation of ICacheService using IDistributedCache.
/// Provides distributed caching functionality with support for Redis or in-memory cache.
/// </summary>
public class CacheService : ICacheService
{
    private readonly IDistributedCache _distributedCache;
    private readonly ILogger<CacheService> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public CacheService(IDistributedCache distributedCache, ILogger<CacheService> logger)
    {
        _distributedCache = distributedCache;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var cachedData = await _distributedCache.GetStringAsync(key, cancellationToken);

            if (string.IsNullOrEmpty(cachedData))
            {
                _logger.LogDebug("Cache miss for key: {CacheKey}", key);
                return null;
            }

            _logger.LogDebug("Cache hit for key: {CacheKey}", key);
            return JsonSerializer.Deserialize<T>(cachedData, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving data from cache for key: {CacheKey}", key);
            return null;
        }
    }

    /// <inheritdoc />
    public async Task SetAsync<T>(string key, T value, TimeSpan absoluteExpiration, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var serializedData = JsonSerializer.Serialize(value, JsonOptions);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = absoluteExpiration
            };

            await _distributedCache.SetStringAsync(key, serializedData, options, cancellationToken);
            _logger.LogDebug("Data cached successfully for key: {CacheKey} with expiration: {Expiration}", key, absoluteExpiration);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting data in cache for key: {CacheKey}", key);
        }
    }

    /// <inheritdoc />
    public async Task SetWithSlidingExpirationAsync<T>(string key, T value, TimeSpan slidingExpiration, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var serializedData = JsonSerializer.Serialize(value, JsonOptions);

            var options = new DistributedCacheEntryOptions
            {
                SlidingExpiration = slidingExpiration
            };

            await _distributedCache.SetStringAsync(key, serializedData, options, cancellationToken);
            _logger.LogDebug("Data cached successfully for key: {CacheKey} with sliding expiration: {Expiration}", key, slidingExpiration);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting data in cache for key: {CacheKey}", key);
        }
    }

    /// <inheritdoc />
    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await _distributedCache.RemoveAsync(key, cancellationToken);
            _logger.LogDebug("Cache entry removed for key: {CacheKey}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing data from cache for key: {CacheKey}", key);
        }
    }

    /// <inheritdoc />
    public async Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, TimeSpan absoluteExpiration, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            // Try to get from cache first
            var cachedData = await GetAsync<T>(key, cancellationToken);
            if (cachedData != null)
            {
                return cachedData;
            }

            // Cache miss - execute factory to get the data
            _logger.LogDebug("Cache miss for key: {CacheKey}, executing factory function", key);
            var data = await factory();

            // Store in cache for next time
            await SetAsync(key, data, absoluteExpiration, cancellationToken);

            return data;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetOrAddAsync for key: {CacheKey}", key);

            // If caching fails, still execute the factory to get the data
            return await factory();
        }
    }

    /// <inheritdoc />
    public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        // Note: This is a simplified implementation. In production with Redis,
        // you would use SCAN with pattern matching to find and delete keys.
        // For now, we just log a warning as this feature requires additional implementation.
        _logger.LogWarning("RemoveByPrefixAsync called with prefix: {Prefix}. This operation requires Redis SCAN implementation.", prefix);

        // This would require access to the Redis ConnectionMultiplexer to perform
        // pattern-based key deletion, which is not available through IDistributedCache interface.
        // For production use, inject IConnectionMultiplexer and implement pattern-based deletion.

        await Task.CompletedTask;
    }
}
