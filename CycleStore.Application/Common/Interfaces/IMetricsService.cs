namespace CycleStore.Application.Common.Interfaces;

/// <summary>
/// Service for tracking custom business metrics and telemetry
/// </summary>
public interface IMetricsService
{
    /// <summary>
    /// Increments a counter metric
    /// </summary>
    void IncrementCounter(string metricName, Dictionary<string, string>? tags = null);

    /// <summary>
    /// Records a gauge value (current state)
    /// </summary>
    void RecordGauge(string metricName, double value, Dictionary<string, string>? tags = null);

    /// <summary>
    /// Records a histogram/timing value
    /// </summary>
    void RecordHistogram(string metricName, double value, Dictionary<string, string>? tags = null);

    /// <summary>
    /// Tracks a business event with custom properties
    /// </summary>
    void TrackEvent(string eventName, Dictionary<string, string>? properties = null, Dictionary<string, double>? metrics = null);

    /// <summary>
    /// Tracks a dependency call (external service, database, etc.)
    /// </summary>
    void TrackDependency(string dependencyType, string dependencyName, string? data, DateTimeOffset startTime, TimeSpan duration, bool success);

    /// <summary>
    /// Tracks an exception with context
    /// </summary>
    void TrackException(Exception exception, Dictionary<string, string>? properties = null);

    /// <summary>
    /// Tracks a page view or screen view
    /// </summary>
    void TrackPageView(string pageName, Dictionary<string, string>? properties = null);

    /// <summary>
    /// Tracks a custom metric over time
    /// </summary>
    void TrackMetric(string metricName, double value, Dictionary<string, string>? properties = null);
}
