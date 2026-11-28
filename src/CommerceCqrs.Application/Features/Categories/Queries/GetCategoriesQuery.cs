using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Categories.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Categories.Queries;

public sealed record GetCategoriesQuery(bool IncludeInactive = false)
    : IQuery<Result<IReadOnlyList<CategoryModel>>>, ICacheableQuery
{
    public string CacheKey => $"categories:all:inactive={IncludeInactive}";
    public string CacheGroup => CacheGroups.Categories;
}
