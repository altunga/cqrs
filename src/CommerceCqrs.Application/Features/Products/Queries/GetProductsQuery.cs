using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Models;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Products.Queries;

public sealed record GetProductsQuery(
    int Skip = 0,
    int Take = 20,
    Guid? CategoryId = null,
    string? Search = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool? LowStockOnly = null,
    bool? FeaturedOnly = null,
    string SortBy = "name",
    bool SortDesc = false)
    : IQuery<Result<PagedResult<ProductModel>>>, ICacheableQuery
{
    public string CacheKey =>
        $"products:list:skip={Skip}:take={Take}:cat={CategoryId}:q={Search}:min={MinPrice}:max={MaxPrice}:low={LowStockOnly}:feat={FeaturedOnly}:sort={SortBy}:desc={SortDesc}";

    public string CacheGroup => CacheGroups.Products;
}
