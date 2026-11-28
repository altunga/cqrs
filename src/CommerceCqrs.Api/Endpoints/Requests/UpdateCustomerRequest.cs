using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Domain.Enums;

namespace CommerceCqrs.Api.Endpoints.Requests;

public sealed record UpdateCustomerRequest(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    CustomerTier Tier,
    bool IsActive,
    AddressModel ShippingAddress);
