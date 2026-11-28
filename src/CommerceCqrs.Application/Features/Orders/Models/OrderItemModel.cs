namespace CommerceCqrs.Application.Features.Orders.Models;

public sealed record OrderItemModel(
    Guid Id,
    Guid ProductId,
    string ProductSku,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);
