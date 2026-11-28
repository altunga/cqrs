using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Application.Features.Orders.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Orders.Commands;

public sealed record PlaceOrderCommand(
    Guid CustomerId,
    AddressModel? ShippingAddress,
    string? Notes,
    IReadOnlyList<CreateOrderItemRequest> Items)
    : ICommand<Result<OrderModel>>, ICacheInvalidatingCommand
{
    public IReadOnlyCollection<string> CacheGroupsToInvalidate =>
        [CacheGroups.Orders, CacheGroups.Products, CacheGroups.Analytics];
}
