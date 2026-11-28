using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Categories.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Categories.Queries;

public sealed record GetCategoryByIdQuery(Guid Id)
    : IQuery<Result<CategoryModel>>, ICacheableQuery
{
    public string CacheKey => $"categories:id:{Id}";
    public string CacheGroup => CacheGroups.Categories;
}
