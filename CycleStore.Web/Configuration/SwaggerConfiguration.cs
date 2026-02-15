using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CycleStore.Web.Configuration;

/// <summary>
/// Configuration for Swagger/OpenAPI documentation
/// </summary>
public static class SwaggerConfiguration
{
    /// <summary>
    /// Configure Swagger services with API versioning support
    /// </summary>
    public static IServiceCollection Configure(IServiceCollection services)
    {
        services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();

        services.AddSwaggerGen(options =>
        {
            // Add XML comments from the Web project
            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
            }

            // Add XML comments from the Application project if available
            var applicationXmlFile = "CycleStore.Application.xml";
            var applicationXmlPath = Path.Combine(AppContext.BaseDirectory, applicationXmlFile);
            if (File.Exists(applicationXmlPath))
            {
                options.IncludeXmlComments(applicationXmlPath);
            }

            // Add security definition for JWT Bearer token
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = @"JWT Authorization header using the Bearer scheme.
                      Enter 'Bearer' [space] and then your token in the text input below.
                      Example: 'Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...'",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header
                    },
                    Array.Empty<string>()
                }
            });

            // Use full schema names to avoid conflicts
            options.CustomSchemaIds(type => type.FullName?.Replace("+", "."));

            // Add custom operation filters
            options.OperationFilter<SwaggerDefaultValuesFilter>();
            options.OperationFilter<SwaggerExamplesFilter>();

            // Order actions by their defined order
            options.OrderActionsBy(apiDesc =>
                $"{apiDesc.ActionDescriptor.RouteValues["controller"]}_{apiDesc.HttpMethod}");

            // Enable annotations for better documentation
            options.EnableAnnotations();

            // Add response examples
            options.DescribeAllParametersInCamelCase();
        });

        return services;
    }
}

/// <summary>
/// Configures Swagger generation options for API versioning
/// </summary>
public class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;
    private readonly IWebHostEnvironment _environment;

    public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider, IWebHostEnvironment environment)
    {
        _provider = provider;
        _environment = environment;
    }

    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in _provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description));
        }
    }

    private OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
    {
        var info = new OpenApiInfo
        {
            Title = "CycleStore API",
            Version = description.ApiVersion.ToString(),
            Description = BuildDescription(description),
            Contact = new OpenApiContact
            {
                Name = "CycleStore Development Team",
                Email = "support@cyclestore.com",
                Url = new Uri("https://cyclestore.com/support")
            },
            License = new OpenApiLicense
            {
                Name = "MIT License",
                Url = new Uri("https://opensource.org/licenses/MIT")
            },
            TermsOfService = new Uri("https://cyclestore.com/terms")
        };

        if (description.IsDeprecated)
        {
            info.Description += " **This API version has been deprecated.**";
        }

        return info;
    }

    private string BuildDescription(ApiVersionDescription description)
    {
        var environment = _environment.IsDevelopment() ? "Development" : "Production";

        return $@"
## CycleStore API - {description.ApiVersion}

A modern ASP.NET Core Web API built with **Clean Architecture** principles.

### Features
- **CQRS Pattern** with MediatR
- **Repository Pattern** with Unit of Work
- **JWT Authentication** for secure access
- **API Versioning** for backward compatibility
- **Rate Limiting** to prevent abuse
- **Distributed Caching** with Redis
- **Health Checks** for monitoring
- **Structured Logging** with Serilog
- **Request/Response Validation** with FluentValidation

### API Conventions
- **Pagination**: Use `pageNumber` and `pageSize` query parameters
- **Sorting**: Use `sortBy` and `sortOrder` (asc/desc) query parameters
- **Filtering**: Use `search`, `category`, `minPrice`, `maxPrice` query parameters
- **Response Format**: All responses follow the standard ApiResponse&lt;T&gt; wrapper
- **Error Handling**: Errors return ErrorResponse with detailed information
- **Rate Limits**: 100 requests per minute per IP address

### Environment
Running in **{environment}** mode.

### Base URL
- Development: `https://localhost:5001/api/{description.ApiVersion}`
- Production: `https://api.cyclestore.com/api/{description.ApiVersion}`
";
    }
}

/// <summary>
/// Adds default values to Swagger documentation
/// </summary>
public class SwaggerDefaultValuesFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var apiDescription = context.ApiDescription;

        // Check if the API is deprecated (using CustomAttributes or ActionDescriptor)
        operation.Deprecated |= apiDescription.CustomAttributes().OfType<ObsoleteAttribute>().Any();

        if (operation.Parameters == null)
            return;

        foreach (var parameter in operation.Parameters)
        {
            var description = apiDescription.ParameterDescriptions
                .First(p => p.Name == parameter.Name);

            parameter.Description ??= description.ModelMetadata?.Description;

            if (parameter.Schema.Default == null && description.DefaultValue != null)
            {
                parameter.Schema.Default = new Microsoft.OpenApi.Any.OpenApiString(
                    description.DefaultValue.ToString());
            }

            parameter.Required |= description.IsRequired;
        }
    }
}

/// <summary>
/// Adds example values to Swagger documentation
/// </summary>
public class SwaggerExamplesFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // Add example responses
        if (operation.Responses.TryGetValue("200", out var response200))
        {
            response200.Description ??= "Success - Returns the requested data";
        }

        if (operation.Responses.TryGetValue("201", out var response201))
        {
            response201.Description ??= "Created - Resource created successfully";
        }

        if (operation.Responses.TryGetValue("204", out var response204))
        {
            response204.Description ??= "No Content - Operation completed successfully";
        }

        if (operation.Responses.TryGetValue("400", out var response400))
        {
            response400.Description ??= "Bad Request - Invalid input or validation error";
        }

        if (operation.Responses.TryGetValue("401", out var response401))
        {
            response401.Description ??= "Unauthorized - Authentication required or failed";
        }

        if (operation.Responses.TryGetValue("403", out var response403))
        {
            response403.Description ??= "Forbidden - Insufficient permissions";
        }

        if (operation.Responses.TryGetValue("404", out var response404))
        {
            response404.Description ??= "Not Found - Resource does not exist";
        }

        if (operation.Responses.TryGetValue("429", out var response429))
        {
            response429.Description ??= "Too Many Requests - Rate limit exceeded";
        }

        if (operation.Responses.TryGetValue("500", out var response500))
        {
            response500.Description ??= "Internal Server Error - An unexpected error occurred";
        }
    }
}
