using CommerceCqrs.Application.Features.Customers;
using CommerceCqrs.Application.Features.Customers.Commands;
using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Domain.Entities;
using CommerceCqrs.Domain.ValueObjects;
using Riok.Mapperly.Abstractions;

namespace CommerceCqrs.Application.Common.Mapping;

[Mapper]
public partial class CustomerMapper : ICustomerMapper
{
    [MapperIgnoreSource(nameof(Customer.Orders))]
    [MapperIgnoreSource(nameof(Customer.IsDeleted))]
    [MapperIgnoreSource(nameof(Customer.DeletedAtUtc))]
    public partial CustomerModel ToModel(Customer entity);

    public partial AddressModel ToAddressModel(Address address);
    public partial IReadOnlyList<CustomerModel> ToModelList(IReadOnlyList<Customer> entities);
    public partial Address ToAddress(AddressModel model);

    [MapperIgnoreSource(nameof(CreateCustomerCommand.CacheGroupsToInvalidate))]
    [MapperIgnoreTarget(nameof(Customer.Id))]
    [MapperIgnoreTarget(nameof(Customer.IsActive))]
    [MapperIgnoreTarget(nameof(Customer.Orders))]
    [MapperIgnoreTarget(nameof(Customer.CreatedAtUtc))]
    [MapperIgnoreTarget(nameof(Customer.UpdatedAtUtc))]
    [MapperIgnoreTarget(nameof(Customer.IsDeleted))]
    [MapperIgnoreTarget(nameof(Customer.DeletedAtUtc))]
    public partial Customer ToEntity(CreateCustomerCommand command);

    [MapperIgnoreSource(nameof(UpdateCustomerCommand.Id))]
    [MapperIgnoreSource(nameof(UpdateCustomerCommand.CacheGroupsToInvalidate))]
    [MapperIgnoreTarget(nameof(Customer.Id))]
    [MapperIgnoreTarget(nameof(Customer.Orders))]
    [MapperIgnoreTarget(nameof(Customer.CreatedAtUtc))]
    [MapperIgnoreTarget(nameof(Customer.UpdatedAtUtc))]
    [MapperIgnoreTarget(nameof(Customer.IsDeleted))]
    [MapperIgnoreTarget(nameof(Customer.DeletedAtUtc))]
    public partial void ApplyUpdate(UpdateCustomerCommand command, Customer target);
}
