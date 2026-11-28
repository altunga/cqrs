using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Products.Queries;

public sealed record FindProductQuery(ProductLookup Lookup)
    : IQuery<Result<ProductModel>>, ICacheableQuery
{
    public string CacheKey => Lookup switch
    {
        Guid id => $"products:id:{id}",
        string sku => $"products:sku:{sku.Trim().ToUpperInvariant()}"
    };

    public string CacheGroup => CacheGroups.Products;
}
