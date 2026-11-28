using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Models;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Orders.Models;
using CommerceCqrs.Domain.Enums;
using Mediator;

namespace CommerceCqrs.Application.Features.Orders.Queries;

public sealed record GetOrdersQuery(
    int Skip = 0,
    int Take = 20,
    Guid? CustomerId = null,
    OrderStatus? Status = null)
    : IQuery<Result<PagedResult<OrderSummaryModel>>>, ICacheableQuery
{
    public string CacheKey => $"orders:list:skip={Skip}:take={Take}:cust={CustomerId}:st={Status}";
    public string CacheGroup => CacheGroups.Orders;
}
