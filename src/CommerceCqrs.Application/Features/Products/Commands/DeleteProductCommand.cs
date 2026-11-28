using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using Mediator;

namespace CommerceCqrs.Application.Features.Products.Commands;

public sealed record DeleteProductCommand(Guid Id)
    : ICommand<Result>, ICacheInvalidatingCommand
{
    public IReadOnlyCollection<string> CacheGroupsToInvalidate => [CacheGroups.Products, CacheGroups.Analytics];
}
