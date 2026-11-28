using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Customers.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Customers.Queries;

public sealed record GetCustomerByIdQuery(Guid Id)
    : IQuery<Result<CustomerModel>>, ICacheableQuery
{
    public string CacheKey => $"customers:id:{Id}";
    public string CacheGroup => CacheGroups.Customers;
}
