using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Products.Queries;

public sealed record GetProductByIdQuery(Guid Id)
    : IQuery<Result<ProductModel>>, ICacheableQuery
{
    public string CacheKey => $"products:id:{Id}";
    public string CacheGroup => CacheGroups.Products;
}
