using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using Mediator;

namespace CommerceCqrs.Application.Features.Customers.Commands;

public sealed record DeleteCustomerCommand(Guid Id)
    : ICommand<Result>, ICacheInvalidatingCommand
{
    public IReadOnlyCollection<string> CacheGroupsToInvalidate => [CacheGroups.Customers, CacheGroups.Analytics];
}
