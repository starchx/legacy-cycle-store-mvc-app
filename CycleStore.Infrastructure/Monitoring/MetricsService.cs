using CycleStore.Application.Common.Interfaces;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.Extensions.Logging;

namespace CycleStore.Infrastructure.Monitoring;

/// <summary>
/// Service for tracking custom business metrics and telemetry using Application Insights
/// </summary>
public class MetricsService : IMetricsService
{
    private readonly TelemetryClient? _telemetryClient;
    private readonly ILogger<MetricsService> _logger;

    public MetricsService(ILogger<MetricsService> logger, TelemetryClient? telemetryClient = null)
    {
        _logger = logger;
        _telemetryClient = telemetryClient;
    }

    public void IncrementCounter(string metricName, Dictionary<string, string>? tags = null)
    {
        _logger.LogInformation("Counter: {MetricName} incremented {@Tags}", metricName, tags);

        if (_telemetryClient != null)
        {
            _telemetryClient.GetMetric(metricName).TrackValue(1);
        }
    }

    public void RecordGauge(string metricName, double value, Dictionary<string, string>? tags = null)
    {
        _logger.LogInformation("Gauge: {MetricName} = {Value} {@Tags}", metricName, value, tags);

        if (_telemetryClient != null)
        {
            _telemetryClient.GetMetric(metricName).TrackValue(value);
        }
    }

    public void RecordHistogram(string metricName, double value, Dictionary<string, string>? tags = null)
    {
        _logger.LogInformation("Histogram: {MetricName} = {Value} {@Tags}", metricName, value, tags);

        if (_telemetryClient != null)
        {
            _telemetryClient.TrackMetric(metricName, value, tags);
        }
    }

    public void TrackEvent(string eventName, Dictionary<string, string>? properties = null, Dictionary<string, double>? metrics = null)
    {
        _logger.LogInformation("Event: {EventName} {@Properties} {@Metrics}", eventName, properties, metrics);

        if (_telemetryClient != null)
        {
            _telemetryClient.TrackEvent(eventName, properties, metrics);
        }
    }

    public void TrackDependency(string dependencyType, string dependencyName, string? data, DateTimeOffset startTime, TimeSpan duration, bool success)
    {
        _logger.LogInformation(
            "Dependency: {DependencyType}.{DependencyName} - Duration: {DurationMs}ms, Success: {Success}",
            dependencyType,
            dependencyName,
            duration.TotalMilliseconds,
            success);

        if (_telemetryClient != null)
        {
            _telemetryClient.TrackDependency(dependencyType, dependencyName, data, startTime, duration, success);
        }
    }

    public void TrackException(Exception exception, Dictionary<string, string>? properties = null)
    {
        _logger.LogError(exception, "Exception tracked: {ExceptionType} {@Properties}", exception.GetType().Name, properties);

        if (_telemetryClient != null)
        {
            var exceptionTelemetry = new ExceptionTelemetry(exception);
            if (properties != null)
            {
                foreach (var prop in properties)
                {
                    exceptionTelemetry.Properties[prop.Key] = prop.Value;
                }
            }
            _telemetryClient.TrackException(exceptionTelemetry);
        }
    }

    public void TrackPageView(string pageName, Dictionary<string, string>? properties = null)
    {
        _logger.LogInformation("PageView: {PageName} {@Properties}", pageName, properties);

        if (_telemetryClient != null)
        {
            _telemetryClient.TrackPageView(pageName);
        }
    }

    public void TrackMetric(string metricName, double value, Dictionary<string, string>? properties = null)
    {
        _logger.LogInformation("Metric: {MetricName} = {Value} {@Properties}", metricName, value, properties);

        if (_telemetryClient != null)
        {
            _telemetryClient.TrackMetric(metricName, value, properties);
        }
    }
}
