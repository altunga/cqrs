using CommerceCqrs.Domain.Enums;

namespace CommerceCqrs.Application.Features.Orders.Models;

public sealed record OrderSummaryModel(
    Guid Id,
    string OrderNumber,
    Guid CustomerId,
    string CustomerName,
    OrderStatus Status,
    decimal TotalAmount,
    string Currency,
    int ItemCount,
    DateTimeOffset OrderedAtUtc);
