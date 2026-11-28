using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Categories.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Categories.Commands;

public sealed record CreateCategoryCommand(
    string Name,
    string Slug,
    string Description,
    int DisplayOrder,
    bool IsActive = true)
    : ICommand<Result<CategoryModel>>, ICacheInvalidatingCommand
{
    public IReadOnlyCollection<string> CacheGroupsToInvalidate => [CacheGroups.Categories, CacheGroups.Analytics];
}
