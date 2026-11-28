using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Orders.Models;
using CommerceCqrs.Domain.Enums;
using Mediator;

namespace CommerceCqrs.Application.Features.Orders.Commands;

public sealed record UpdateOrderStatusCommand(Guid Id, OrderStatus NewStatus)
    : ICommand<Result<OrderModel>>, ICacheInvalidatingCommand
{
    public IReadOnlyCollection<string> CacheGroupsToInvalidate =>
        [CacheGroups.Orders, CacheGroups.Products, CacheGroups.Analytics];
}
