namespace CommerceCqrs.Application.Features.Orders.Models;

public sealed record CreateOrderItemRequest(Guid ProductId, int Quantity);
