using Mediator;

namespace CommerceCqrs.Application.Features.Orders.Notifications;

public sealed record OrderPlacedNotification(
    Guid OrderId,
    string OrderNumber,
    Guid CustomerId,
    decimal TotalAmount,
    int ItemCount) : INotification;
