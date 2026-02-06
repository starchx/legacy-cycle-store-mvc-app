using MediatR;
using Microsoft.Extensions.Logging;

namespace AdventureWorks.Application.Common.Behaviours;

/// <summary>
/// Pipeline behavior for authorization checks.
/// This is a placeholder implementation that can be extended with actual authorization logic
/// such as checking user roles, permissions, or policies before command/query execution.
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

        // TODO: Implement actual authorization logic here
        // For example:
        // - Check if user is authenticated
        // - Verify user has required roles or permissions
        // - Validate authorization policies
        // - Throw ForbiddenAccessException if unauthorized
        
        _logger.LogInformation("Authorization check passed for {RequestName}", requestName);

        return await next();
    }
}
