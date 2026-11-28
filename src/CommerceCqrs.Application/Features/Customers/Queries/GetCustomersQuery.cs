using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Models;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Domain.Enums;
using Mediator;

namespace CommerceCqrs.Application.Features.Customers.Queries;

public sealed record GetCustomersQuery(
    int Skip = 0,
    int Take = 20,
    CustomerTier? Tier = null,
    string? Search = null)
    : IQuery<Result<PagedResult<CustomerModel>>>, ICacheableQuery
{
    public string CacheKey => $"customers:list:skip={Skip}:take={Take}:tier={Tier}:q={Search}";
    public string CacheGroup => CacheGroups.Customers;
}
