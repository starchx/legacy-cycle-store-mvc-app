using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace CycleStore.Web.Configuration;

/// <summary>
/// Configuration for API versioning
/// </summary>
public static class ApiVersioningConfiguration
{
    /// <summary>
    /// Configures API versioning with URL path or header-based versioning
    /// </summary>
    public static IServiceCollection ConfigureApiVersioning(this IServiceCollection services, IConfiguration configuration)
    {
        var versioningMethod = configuration.GetValue<string>("ApiVersioning:Method", "UrlSegment");

        services.AddApiVersioning(options =>
        {
            // Reporting api versions will return the headers
            // "api-supported-versions" and "api-deprecated-versions"
            options.ReportApiVersions = true;

            // Default API version when none is specified
            options.DefaultApiVersion = new ApiVersion(1, 0);

            // Automatically assume default version when client doesn't specify one
            options.AssumeDefaultVersionWhenUnspecified = true;

            // Configure versioning method based on configuration
            switch (versioningMethod.ToLower())
            {
                case "header":
                    // Header-based versioning: X-API-Version: 1.0
                    options.ApiVersionReader = new HeaderApiVersionReader("X-API-Version");
                    break;

                case "querystring":
                    // Query string versioning: /api/products?api-version=1.0
                    options.ApiVersionReader = new QueryStringApiVersionReader("api-version");
                    break;

                case "mediatype":
                    // Media type versioning: Accept: application/json;v=1.0
                    options.ApiVersionReader = new MediaTypeApiVersionReader("v");
                    break;

                case "urlsegment":
                default:
                    // URL segment versioning: /api/v1/products
                    options.ApiVersionReader = new UrlSegmentApiVersionReader();
                    break;
            }

            // Support multiple versioning methods simultaneously
            // Uncomment to allow clients to specify version in multiple ways
            // options.ApiVersionReader = ApiVersionReader.Combine(
            //     new UrlSegmentApiVersionReader(),
            //     new HeaderApiVersionReader("X-API-Version"),
            //     new QueryStringApiVersionReader("api-version")
            // );
        })
        .AddApiExplorer(options =>
        {
            // Add the versioned api explorer, which also adds IApiVersionDescriptionProvider
            // Format: 'v'major[.minor][-status]
            options.GroupNameFormat = "'v'VVV";

            // Substitute the version into route templates
            options.SubstituteApiVersionInUrl = versioningMethod.Equals("UrlSegment", StringComparison.OrdinalIgnoreCase);

            // Add a default version to routes that don't have one
            options.AssumeDefaultVersionWhenUnspecified = true;
        });

        // Configure API behavior options
        services.Configure<ApiBehaviorOptions>(options =>
        {
            // Custom model validation response using ProblemDetails
            options.InvalidModelStateResponseFactory = context =>
            {
                var problemDetails = new ValidationProblemDetails(context.ModelState)
                {
                    Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    Title = "One or more validation errors occurred.",
                    Status = StatusCodes.Status400BadRequest,
                    Instance = context.HttpContext.Request.Path,
                    Detail = "Please refer to the errors property for additional details."
                };

                // Add correlation ID if available
                if (context.HttpContext.Items.TryGetValue("CorrelationId", out var correlationId))
                {
                    problemDetails.Extensions["correlationId"] = correlationId;
                }

                problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

                return new BadRequestObjectResult(problemDetails)
                {
                    ContentTypes = { "application/problem+json" }
                };
            };

            // Suppress inference rules for automatic 400 responses
            // This gives us more control over validation responses
            options.SuppressMapClientErrors = false;
            options.SuppressModelStateInvalidFilter = false;
        });

        return services;
    }
}
