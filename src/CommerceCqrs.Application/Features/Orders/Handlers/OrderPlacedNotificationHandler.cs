using Mediator;
using Microsoft.Extensions.Logging;

namespace CommerceCqrs.Application.Features.Orders.Notifications;

public sealed partial class OrderPlacedNotificationHandler : INotificationHandler<OrderPlacedNotification>
{
    private readonly ILogger<OrderPlacedNotificationHandler> _logger;

    public OrderPlacedNotificationHandler(ILogger<OrderPlacedNotificationHandler> logger)
    {
        _logger = logger;
    }

    public ValueTask Handle(OrderPlacedNotification notification, CancellationToken cancellationToken)
    {
        LogOrderPlaced(
            _logger,
            notification.OrderNumber,
            notification.CustomerId,
            notification.ItemCount,
            notification.TotalAmount);
        return ValueTask.CompletedTask;
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Order {OrderNumber} placed by customer {CustomerId} with {ItemCount} items totaling {TotalAmount:C}")]
    private static partial void LogOrderPlaced(
        ILogger logger,
        string orderNumber,
        Guid customerId,
        int itemCount,
        decimal totalAmount);
}
