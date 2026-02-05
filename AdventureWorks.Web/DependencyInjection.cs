using System.Reflection;
using AdventureWorks.Web.Endpoints;
using AdventureWorks.Web.Infrastructure;

namespace AdventureWorks.Web;

public static class DependencyInjection
{
    public static IServiceCollection AddWebServices(this IServiceCollection services)
    {
        // Add exception handler
        services.AddExceptionHandler<CustomExceptionHandler>();
        services.AddProblemDetails();

        // Add API documentation
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "AdventureWorks API",
                Version = "v1",
                Description = "AdventureWorks Clean Architecture API"
            });
        });

        // Add health checks
        services.AddHealthChecks();

        return services;
    }

    public static WebApplication MapEndpoints(this WebApplication app)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var endpointGroupType = typeof(EndpointGroupBase);

        var endpointGroupTypes = assembly.GetExportedTypes()
            .Where(t => t.IsSubclassOf(endpointGroupType));

        foreach (var type in endpointGroupTypes)
        {
            if (Activator.CreateInstance(type) is EndpointGroupBase instance)
            {
                instance.Map(app);
            }
        }

        return app;
    }
}
