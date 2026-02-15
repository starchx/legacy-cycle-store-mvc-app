using CycleStore.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace CycleStore.Infrastructure.Monitoring;

/// <summary>
/// Service for tracking business-specific metrics and KPIs
/// </summary>
public class BusinessMetricsService
{
    private readonly IMetricsService _metricsService;
    private readonly ILogger<BusinessMetricsService> _logger;

    public BusinessMetricsService(IMetricsService metricsService, ILogger<BusinessMetricsService> logger)
    {
        _metricsService = metricsService;
        _logger = logger;
    }

    #region Product Metrics

    /// <summary>
    /// Tracks product creation
    /// </summary>
    public void TrackProductCreated(int productId, string productName, string category)
    {
        _logger.LogInformation(
            "Business Metric: Product created - ID: {ProductId}, Name: {ProductName}, Category: {Category}",
            productId,
            productName,
            category);

        _metricsService.IncrementCounter("business.products.created", new Dictionary<string, string>
        {
            { "category", category }
        });

        _metricsService.TrackEvent("ProductCreated", new Dictionary<string, string>
        {
            { "productId", productId.ToString() },
            { "productName", productName },
            { "category", category }
        });
    }

    /// <summary>
    /// Tracks product update
    /// </summary>
    public void TrackProductUpdated(int productId, string productName)
    {
        _logger.LogInformation(
            "Business Metric: Product updated - ID: {ProductId}, Name: {ProductName}",
            productId,
            productName);

        _metricsService.IncrementCounter("business.products.updated");
        _metricsService.TrackEvent("ProductUpdated", new Dictionary<string, string>
        {
            { "productId", productId.ToString() },
            { "productName", productName }
        });
    }

    /// <summary>
    /// Tracks product deletion
    /// </summary>
    public void TrackProductDeleted(int productId)
    {
        _logger.LogInformation("Business Metric: Product deleted - ID: {ProductId}", productId);

        _metricsService.IncrementCounter("business.products.deleted");
        _metricsService.TrackEvent("ProductDeleted", new Dictionary<string, string>
        {
            { "productId", productId.ToString() }
        });
    }

    /// <summary>
    /// Tracks product view
    /// </summary>
    public void TrackProductViewed(int productId, string productName)
    {
        _metricsService.IncrementCounter("business.products.viewed", new Dictionary<string, string>
        {
            { "productId", productId.ToString() }
        });
    }

    #endregion

    #region Order Metrics

    /// <summary>
    /// Tracks order placement
    /// </summary>
    public void TrackOrderPlaced(int orderId, decimal totalAmount, int itemCount, string customerId)
    {
        _logger.LogInformation(
            "Business Metric: Order placed - OrderID: {OrderId}, Amount: {Amount}, Items: {ItemCount}, Customer: {CustomerId}",
            orderId,
            totalAmount,
            itemCount,
            customerId);

        _metricsService.IncrementCounter("business.orders.placed");
        _metricsService.RecordHistogram("business.orders.amount", (double)totalAmount);
        _metricsService.RecordHistogram("business.orders.items", itemCount);

        _metricsService.TrackEvent("OrderPlaced",
            new Dictionary<string, string>
            {
                { "orderId", orderId.ToString() },
                { "customerId", customerId }
            },
            new Dictionary<string, double>
            {
                { "totalAmount", (double)totalAmount },
                { "itemCount", itemCount }
            });
    }

    /// <summary>
    /// Tracks order completion
    /// </summary>
    public void TrackOrderCompleted(int orderId, decimal totalAmount)
    {
        _logger.LogInformation(
            "Business Metric: Order completed - OrderID: {OrderId}, Amount: {Amount}",
            orderId,
            totalAmount);

        _metricsService.IncrementCounter("business.orders.completed");
        _metricsService.RecordHistogram("business.orders.completed.amount", (double)totalAmount);

        _metricsService.TrackEvent("OrderCompleted",
            new Dictionary<string, string>
            {
                { "orderId", orderId.ToString() }
            },
            new Dictionary<string, double>
            {
                { "totalAmount", (double)totalAmount }
            });
    }

    /// <summary>
    /// Tracks order cancellation
    /// </summary>
    public void TrackOrderCancelled(int orderId, string reason)
    {
        _logger.LogInformation(
            "Business Metric: Order cancelled - OrderID: {OrderId}, Reason: {Reason}",
            orderId,
            reason);

        _metricsService.IncrementCounter("business.orders.cancelled", new Dictionary<string, string>
        {
            { "reason", reason }
        });

        _metricsService.TrackEvent("OrderCancelled", new Dictionary<string, string>
        {
            { "orderId", orderId.ToString() },
            { "reason", reason }
        });
    }

    #endregion

    #region Customer Metrics

    /// <summary>
    /// Tracks customer registration
    /// </summary>
    public void TrackCustomerRegistered(string customerId, string customerType)
    {
        _logger.LogInformation(
            "Business Metric: Customer registered - ID: {CustomerId}, Type: {CustomerType}",
            customerId,
            customerType);

        _metricsService.IncrementCounter("business.customers.registered", new Dictionary<string, string>
        {
            { "customerType", customerType }
        });

        _metricsService.TrackEvent("CustomerRegistered", new Dictionary<string, string>
        {
            { "customerId", customerId },
            { "customerType", customerType }
        });
    }

    /// <summary>
    /// Tracks customer login
    /// </summary>
    public void TrackCustomerLogin(string customerId, bool success)
    {
        _metricsService.IncrementCounter(
            success ? "business.customers.login.success" : "business.customers.login.failure",
            new Dictionary<string, string>
            {
                { "customerId", customerId }
            });
    }

    #endregion

    #region Category Metrics

    /// <summary>
    /// Tracks category creation
    /// </summary>
    public void TrackCategoryCreated(int categoryId, string categoryName)
    {
        _logger.LogInformation(
            "Business Metric: Category created - ID: {CategoryId}, Name: {CategoryName}",
            categoryId,
            categoryName);

        _metricsService.IncrementCounter("business.categories.created");
        _metricsService.TrackEvent("CategoryCreated", new Dictionary<string, string>
        {
            { "categoryId", categoryId.ToString() },
            { "categoryName", categoryName }
        });
    }

    #endregion

    #region Performance Metrics

    /// <summary>
    /// Tracks search operation
    /// </summary>
    public void TrackSearchPerformed(string searchTerm, int resultCount, long durationMs)
    {
        _logger.LogInformation(
            "Business Metric: Search performed - Term: {SearchTerm}, Results: {ResultCount}, Duration: {DurationMs}ms",
            searchTerm,
            resultCount,
            durationMs);

        _metricsService.IncrementCounter("business.search.performed");
        _metricsService.RecordHistogram("business.search.results", resultCount);
        _metricsService.RecordHistogram("business.search.duration", durationMs);

        _metricsService.TrackEvent("SearchPerformed",
            new Dictionary<string, string>
            {
                { "searchTerm", searchTerm }
            },
            new Dictionary<string, double>
            {
                { "resultCount", resultCount },
                { "durationMs", durationMs }
            });
    }

    #endregion
}
