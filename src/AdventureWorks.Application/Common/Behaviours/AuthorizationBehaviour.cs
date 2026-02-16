using MediatR;
using Microsoft.Extensions.Logging;

namespace AdventureWorks.Application.Common.Behaviours;

/// <summary>
/// Pipeline behavior that checks authorization before executing commands or queries.
/// This is a placeholder implementation that can be extended with actual authorization logic
/// when authentication/authorization requirements are defined.
/// </summary>
public class AuthorizationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<AuthorizationBehaviour<TRequest, TResponse>> _logger;

    public AuthorizationBehaviour(ILogger<AuthorizationBehaviour<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        // Log authorization check
        _logger.LogInformation("Authorization check for {RequestName}", requestName);

        // TODO: Implement actual authorization logic when authentication is added
        // Example implementation would:
        // 1. Check if request requires authorization (via attributes or marker interfaces)
        // 2. Get current user from HttpContext or security context
        // 3. Validate user has required permissions/roles
        // 4. Throw ForbiddenAccessException if unauthorized
        
        // For now, allow all requests (read-only application with no authentication)
        // This provides the infrastructure for future authorization implementation

        return await next();
    }
}
