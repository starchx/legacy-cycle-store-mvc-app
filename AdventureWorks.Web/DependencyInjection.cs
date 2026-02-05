using AdventureWorks.Web.Endpoints;
using AdventureWorks.Web.Infrastructure;

namespace AdventureWorks.Web;

public static class DependencyInjection
{
    public static IServiceCollection AddWebServices(this IServiceCollection services)
    {
        services.AddExceptionHandler<CustomExceptionHandler>();

        services.AddEndpointsApiExplorer();
        services.AddOpenApiDocument(configure =>
        {
            configure.Title = "AdventureWorks API";
            configure.Version = "v1";
        });

        return services;
    }
}
