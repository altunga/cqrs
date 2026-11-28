using Mediator;
using Microsoft.Extensions.Logging;

namespace CommerceCqrs.Application.Features.Products.Notifications;

public sealed partial class ProductStockLowNotificationHandler : INotificationHandler<ProductStockLowNotification>
{
    private readonly ILogger<ProductStockLowNotificationHandler> _logger;

    public ProductStockLowNotificationHandler(ILogger<ProductStockLowNotificationHandler> logger)
    {
        _logger = logger;
    }

    public ValueTask Handle(ProductStockLowNotification notification, CancellationToken cancellationToken)
    {
        LogLowStock(_logger, notification.Sku, notification.ProductName, notification.RemainingStock, notification.ReorderLevel);
        return ValueTask.CompletedTask;
    }

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Low stock alert for {Sku} ({ProductName}): remaining {RemainingStock} <= reorder level {ReorderLevel}")]
    private static partial void LogLowStock(ILogger logger, string sku, string productName, int remainingStock, int reorderLevel);
}
