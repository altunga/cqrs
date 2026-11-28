using CommerceCqrs.Application.Features.Customers;
using CommerceCqrs.Application.Features.Customers.Commands;
using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Domain.Entities;
using CommerceCqrs.Domain.ValueObjects;

namespace CommerceCqrs.Application.Common.Mapping;

public interface ICustomerMapper
{
    CustomerModel ToModel(Customer entity);
    AddressModel ToAddressModel(Address address);
    IReadOnlyList<CustomerModel> ToModelList(IReadOnlyList<Customer> entities);
    Address ToAddress(AddressModel model);
    Customer ToEntity(CreateCustomerCommand command);
    void ApplyUpdate(UpdateCustomerCommand command, Customer target);
}
