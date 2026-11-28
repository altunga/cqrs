using CommerceCqrs.Application.Features.Customers;
using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Application.Features.Orders;
using CommerceCqrs.Application.Features.Orders.Models;
using CommerceCqrs.Domain.Entities;
using CommerceCqrs.Domain.ValueObjects;

namespace CommerceCqrs.Application.Common.Mapping;

public interface IOrderMapper
{
    OrderModel ToModel(Order entity);
    OrderSummaryModel ToSummaryModel(Order entity);
    OrderItemModel ToItemModel(OrderItem item);
    AddressModel ToAddressModel(Address address);
    IReadOnlyList<OrderSummaryModel> ToSummaryList(IReadOnlyList<Order> orders);
    Address ToAddress(AddressModel model);
}
