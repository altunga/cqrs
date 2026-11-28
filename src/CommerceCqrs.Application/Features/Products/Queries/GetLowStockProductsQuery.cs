using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Products.Queries;

public sealed record GetLowStockProductsQuery(int? Threshold = null)
    : IQuery<Result<IReadOnlyList<ProductModel>>>, ICacheableQuery
{
    public string CacheKey => $"products:lowstock:t={Threshold}";
    public string CacheGroup => CacheGroups.Products;
}
