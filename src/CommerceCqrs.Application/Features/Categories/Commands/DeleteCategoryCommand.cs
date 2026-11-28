using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using Mediator;

namespace CommerceCqrs.Application.Features.Categories.Commands;

public sealed record DeleteCategoryCommand(Guid Id)
    : ICommand<Result>, ICacheInvalidatingCommand
{
    public IReadOnlyCollection<string> CacheGroupsToInvalidate => [CacheGroups.Categories, CacheGroups.Analytics];
}
