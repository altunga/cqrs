using Mediator;

namespace CommerceCqrs.Application.Features.Products.Notifications;

public sealed record ProductStockLowNotification(
    Guid ProductId,
    string Sku,
    string ProductName,
    int RemainingStock,
    int ReorderLevel) : INotification;
