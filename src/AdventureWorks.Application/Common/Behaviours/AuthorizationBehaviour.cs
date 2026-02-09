using MediatR;
using Microsoft.Extensions.Logging;

namespace AdventureWorks.Application.Common.Behaviours;

/// <summary>
/// Pipeline behavior for authorization checks.
/// This behavior validates that users have appropriate permissions before executing commands/queries.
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
        // Note: In a real implementation, this would:
        // 1. Check for authorization attributes on the request type
        // 2. Validate user identity and claims
        // 3. Check permissions against required roles/policies
        // 4. Throw ForbiddenAccessException if unauthorized
        //
        // For this transformation, we provide a placeholder implementation
        // that can be extended with actual authorization logic as needed.

        var requestName = typeof(TRequest).Name;

        _logger.LogInformation("Authorization check for {RequestName}", requestName);

        // Placeholder for authorization checks
        // In production, implement actual authorization logic here:
        // - Check ICurrentUserService for user identity
        // - Validate against authorization attributes
        // - Check permissions/roles/policies

        return await next();
    }
}
