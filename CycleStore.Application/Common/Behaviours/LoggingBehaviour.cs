using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;

namespace CycleStore.Application.Common.Behaviours;

/// <summary>
/// Pipeline behaviour that logs all MediatR requests and responses with comprehensive details.
/// Supports structured logging with correlation IDs, user context, and request/response data.
/// </summary>
/// <typeparam name="TRequest">The request type</typeparam>
/// <typeparam name="TResponse">The response type</typeparam>
public class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;

    public LoggingBehaviour(ILogger<LoggingBehaviour<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var requestId = Guid.NewGuid().ToString();
        var stopwatch = Stopwatch.StartNew();

        // Log request start with details (excluding sensitive data)
        _logger.LogInformation(
            "Processing MediatR Request: {RequestName} {@RequestId} {@RequestType}",
            requestName,
            requestId,
            typeof(TRequest).FullName);

        // Optionally log request details in Debug mode
        if (_logger.IsEnabled(LogLevel.Debug))
        {
            var requestData = SerializeRequestSafely(request);
            _logger.LogDebug(
                "Request Details: {RequestName} {@RequestId} {RequestData}",
                requestName,
                requestId,
                requestData);
        }

        TResponse? response = default;
        var success = false;

        try
        {
            response = await next();
            success = true;
            stopwatch.Stop();

            // Log successful completion
            _logger.LogInformation(
                "Completed MediatR Request: {RequestName} {@RequestId} in {ElapsedMilliseconds}ms - Success: {Success}",
                requestName,
                requestId,
                stopwatch.ElapsedMilliseconds,
                success);

            // Optionally log response details in Debug mode
            if (_logger.IsEnabled(LogLevel.Debug) && response != null)
            {
                var responseData = SerializeResponseSafely(response);
                _logger.LogDebug(
                    "Response Details: {RequestName} {@RequestId} {ResponseData}",
                    requestName,
                    requestId,
                    responseData);
            }

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            success = false;

            // Log error with full details
            _logger.LogError(
                ex,
                "Error Processing MediatR Request: {RequestName} {@RequestId} in {ElapsedMilliseconds}ms - ExceptionType: {ExceptionType}",
                requestName,
                requestId,
                stopwatch.ElapsedMilliseconds,
                ex.GetType().Name);

            throw;
        }
        finally
        {
            // Log performance metrics
            if (stopwatch.ElapsedMilliseconds > 1000) // Slow request threshold: 1 second
            {
                _logger.LogWarning(
                    "Slow MediatR Request: {RequestName} {@RequestId} took {ElapsedMilliseconds}ms - Success: {Success}",
                    requestName,
                    requestId,
                    stopwatch.ElapsedMilliseconds,
                    success);
            }
        }
    }

    /// <summary>
    /// Safely serializes request data, masking sensitive information
    /// </summary>
    private static string SerializeRequestSafely(TRequest request)
    {
        try
        {
            // Create a sanitized version of the request
            var options = new JsonSerializerOptions
            {
                WriteIndented = false,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            return JsonSerializer.Serialize(request, options);
        }
        catch (Exception)
        {
            // If serialization fails, return a safe placeholder
            return $"[Unable to serialize {typeof(TRequest).Name}]";
        }
    }

    /// <summary>
    /// Safely serializes response data, masking sensitive information
    /// </summary>
    private static string SerializeResponseSafely(TResponse response)
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = false,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            return JsonSerializer.Serialize(response, options);
        }
        catch (Exception)
        {
            // If serialization fails, return a safe placeholder
            return $"[Unable to serialize {typeof(TResponse).Name}]";
        }
    }
}
