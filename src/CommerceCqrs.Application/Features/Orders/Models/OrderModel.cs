using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Domain.Enums;

namespace CommerceCqrs.Application.Features.Orders.Models;

public sealed record OrderModel(
    Guid Id,
    string OrderNumber,
    Guid CustomerId,
    string CustomerName,
    string CustomerEmail,
    OrderStatus Status,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal ShippingCost,
    decimal TotalAmount,
    string Currency,
    string? Notes,
    AddressModel ShippingAddress,
    DateTimeOffset OrderedAtUtc,
    DateTimeOffset? ShippedAtUtc,
    DateTimeOffset? DeliveredAtUtc,
    IReadOnlyList<OrderItemModel> Items);
