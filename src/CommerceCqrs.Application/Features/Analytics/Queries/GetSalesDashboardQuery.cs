using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Analytics.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Analytics.Queries;

public sealed record GetSalesDashboardQuery() : IQuery<Result<SalesDashboardModel>>, ICacheableQuery
{
    public string CacheKey => "analytics:sales-dashboard";
    public string CacheGroup => CacheGroups.Analytics;
    public TimeSpan? AbsoluteExpirationRelativeToNow => TimeSpan.FromMinutes(10);
}
