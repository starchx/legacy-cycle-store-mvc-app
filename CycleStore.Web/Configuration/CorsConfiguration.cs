namespace CycleStore.Web.Configuration;

/// <summary>
/// Configuration for CORS policies
/// </summary>
public static class CorsConfiguration
{
    /// <summary>
    /// Configures CORS with environment-specific policies
    /// </summary>
    public static IServiceCollection ConfigureCorsPolicy(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        services.AddCors(options =>
        {
            // Development policy - Allow all for easier development
            if (environment.IsDevelopment())
            {
                options.AddPolicy("Development", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .WithExposedHeaders("X-Correlation-ID", "X-Response-Time-Ms", "X-Performance-Warning");
                });
            }

            // Production policy - Strict allowed origins from configuration
            options.AddPolicy("Production", policy =>
            {
                var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                    ?? Array.Empty<string>();

                if (allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins)
                          .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH", "OPTIONS")
                          .WithHeaders("Content-Type", "Authorization", "Accept", "X-Correlation-ID")
                          .WithExposedHeaders("X-Correlation-ID", "X-Response-Time-Ms", "X-Performance-Warning")
                          .AllowCredentials()
                          .SetIsOriginAllowedToAllowWildcardSubdomains()
                          .SetPreflightMaxAge(TimeSpan.FromMinutes(10));
                }
                else
                {
                    // If no origins configured, deny all CORS requests
                    policy.WithOrigins("https://example.com") // Dummy origin that doesn't match anything
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                }
            });

            // API-specific policy - For API consumers
            options.AddPolicy("ApiClients", policy =>
            {
                var apiAllowedOrigins = configuration.GetSection("Cors:ApiAllowedOrigins").Get<string[]>()
                    ?? Array.Empty<string>();

                if (apiAllowedOrigins.Length > 0)
                {
                    policy.WithOrigins(apiAllowedOrigins)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .WithExposedHeaders("X-Correlation-ID", "X-Response-Time-Ms", "X-RateLimit-Limit",
                                              "X-RateLimit-Remaining", "X-RateLimit-Reset")
                          .AllowCredentials();
                }
            });

            // Public API policy - For public endpoints (no credentials)
            options.AddPolicy("PublicApi", policy =>
            {
                policy.AllowAnyOrigin()
                      .WithMethods("GET", "OPTIONS")
                      .WithHeaders("Content-Type", "Accept")
                      .WithExposedHeaders("X-Correlation-ID", "X-Response-Time-Ms");
            });

            // Mobile app policy - For mobile applications
            options.AddPolicy("MobileApp", policy =>
            {
                var mobileOrigins = configuration.GetSection("Cors:MobileAllowedOrigins").Get<string[]>()
                    ?? new[] { "capacitor://localhost", "ionic://localhost", "http://localhost" };

                policy.WithOrigins(mobileOrigins)
                      .AllowAnyMethod()
                      .AllowAnyHeader()
                      .AllowCredentials()
                      .WithExposedHeaders("X-Correlation-ID", "X-Response-Time-Ms");
            });

            // Default policy based on environment
            var defaultPolicyName = environment.IsDevelopment() ? "Development" : "Production";
            options.DefaultPolicyName = defaultPolicyName;
        });

        return services;
    }
}
