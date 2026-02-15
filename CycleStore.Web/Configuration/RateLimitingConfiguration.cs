using System.Threading.RateLimiting;

namespace CycleStore.Web.Configuration;

/// <summary>
/// Configuration for rate limiting to prevent API abuse
/// </summary>
public static class RateLimitingConfiguration
{
    /// <summary>
    /// Configures rate limiting policies
    /// </summary>
    public static IServiceCollection ConfigureRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRateLimiter(options =>
        {
            // Global rate limiter - applies to all requests
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                // Use IP address as the partition key
                var clientId = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(clientId, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = configuration.GetValue<int>("RateLimiting:Global:PermitLimit", 1000),
                    Window = TimeSpan.FromMinutes(configuration.GetValue<int>("RateLimiting:Global:WindowMinutes", 1)),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0 // No queuing
                });
            });

            // API-specific rate limiter - stricter limits for API endpoints
            options.AddPolicy("Api", context =>
            {
                var clientId = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(clientId, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = configuration.GetValue<int>("RateLimiting:Api:PermitLimit", 100),
                    Window = TimeSpan.FromMinutes(configuration.GetValue<int>("RateLimiting:Api:WindowMinutes", 1)),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0
                });
            });

            // Authentication endpoints - very strict rate limiting
            options.AddPolicy("Auth", context =>
            {
                var clientId = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(clientId, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = configuration.GetValue<int>("RateLimiting:Auth:PermitLimit", 5),
                    Window = TimeSpan.FromMinutes(configuration.GetValue<int>("RateLimiting:Auth:WindowMinutes", 15)),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0
                });
            });

            // Sliding window rate limiter for burst protection
            options.AddPolicy("Sliding", context =>
            {
                var clientId = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetSlidingWindowLimiter(clientId, _ => new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = configuration.GetValue<int>("RateLimiting:Sliding:PermitLimit", 50),
                    Window = TimeSpan.FromSeconds(configuration.GetValue<int>("RateLimiting:Sliding:WindowSeconds", 30)),
                    SegmentsPerWindow = 3,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0
                });
            });

            // Token bucket limiter for smoother rate limiting
            options.AddPolicy("TokenBucket", context =>
            {
                var clientId = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetTokenBucketLimiter(clientId, _ => new TokenBucketRateLimiterOptions
                {
                    TokenLimit = configuration.GetValue<int>("RateLimiting:TokenBucket:TokenLimit", 100),
                    ReplenishmentPeriod = TimeSpan.FromSeconds(configuration.GetValue<int>("RateLimiting:TokenBucket:ReplenishmentSeconds", 10)),
                    TokensPerPeriod = configuration.GetValue<int>("RateLimiting:TokenBucket:TokensPerPeriod", 20),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0
                });
            });

            // Customize rejection response
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.ContentType = "application/problem+json";

                var retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfterValue)
                    ? retryAfterValue.TotalSeconds
                    : 60;

                context.HttpContext.Response.Headers["Retry-After"] = retryAfter.ToString();

                var problemDetails = new
                {
                    type = "https://tools.ietf.org/html/rfc6585#section-4",
                    title = "Too Many Requests",
                    status = 429,
                    detail = $"Rate limit exceeded. Please retry after {retryAfter} seconds.",
                    instance = context.HttpContext.Request.Path.Value
                };

                await context.HttpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            };
        });

        return services;
    }
}
