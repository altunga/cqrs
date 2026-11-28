using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Domain.Enums;
using Mediator;

namespace CommerceCqrs.Application.Features.Customers.Commands;

public sealed record UpdateCustomerCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    CustomerTier Tier,
    bool IsActive,
    AddressModel ShippingAddress)
    : ICommand<Result<CustomerModel>>, ICacheInvalidatingCommand
{
    public IReadOnlyCollection<string> CacheGroupsToInvalidate =>
        [CacheGroups.Customers, CacheGroups.Orders, CacheGroups.Analytics];
}
