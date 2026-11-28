using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Categories.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Categories.Commands;

public sealed record UpdateCategoryCommand(
    Guid Id,
    string Name,
    string Slug,
    string Description,
    int DisplayOrder,
    bool IsActive)
    : ICommand<Result<CategoryModel>>, ICacheInvalidatingCommand
{
    public IReadOnlyCollection<string> CacheGroupsToInvalidate =>
        [CacheGroups.Categories, CacheGroups.Products, CacheGroups.Analytics];
}
