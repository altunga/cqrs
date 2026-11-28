using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Orders.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Orders.Queries;

public sealed record GetOrderByIdQuery(Guid Id)
    : IQuery<Result<OrderModel>>, ICacheableQuery
{
    public string CacheKey => $"orders:id:{Id}";
    public string CacheGroup => CacheGroups.Orders;
}
