using CommerceCqrs.Domain.Enums;

namespace CommerceCqrs.Application.Features.Customers.Models;

public sealed record CustomerModel(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string PhoneNumber,
    CustomerTier Tier,
    bool IsActive,
    AddressModel ShippingAddress,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc);
