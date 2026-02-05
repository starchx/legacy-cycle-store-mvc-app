namespace AdventureWorks.Web.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        var endpointGroupType = typeof(Endpoints.EndpointGroupBase);
        var assembly = typeof(Program).Assembly;

        var endpointGroupTypes = assembly.GetExportedTypes()
            .Where(t => t.IsSubclassOf(endpointGroupType));

        foreach (var type in endpointGroupTypes)
        {
            if (Activator.CreateInstance(type) is Endpoints.EndpointGroupBase instance)
            {
                instance.Map(app);
            }
        }

        return app;
    }
}
