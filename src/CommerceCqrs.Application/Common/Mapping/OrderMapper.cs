using CommerceCqrs.Application.Features.Customers;
using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Application.Features.Orders;
using CommerceCqrs.Application.Features.Orders.Models;
using CommerceCqrs.Domain.Entities;
using CommerceCqrs.Domain.ValueObjects;
using Riok.Mapperly.Abstractions;

namespace CommerceCqrs.Application.Common.Mapping;

[Mapper]
public partial class OrderMapper : IOrderMapper
{
    [MapProperty(new[] { nameof(Order.Customer), nameof(Customer.FullName) }, new[] { nameof(OrderModel.CustomerName) })]
    [MapProperty(new[] { nameof(Order.Customer), nameof(Customer.Email) }, new[] { nameof(OrderModel.CustomerEmail) })]
    [MapperIgnoreSource(nameof(Order.CreatedAtUtc))]
    [MapperIgnoreSource(nameof(Order.UpdatedAtUtc))]
    [MapperIgnoreSource(nameof(Order.IsDeleted))]
    [MapperIgnoreSource(nameof(Order.DeletedAtUtc))]
    public partial OrderModel ToModel(Order entity);

    [MapProperty(new[] { nameof(Order.Customer), nameof(Customer.FullName) }, new[] { nameof(OrderSummaryModel.CustomerName) })]
    [MapProperty(new[] { nameof(Order.Items), nameof(ICollection<OrderItem>.Count) }, new[] { nameof(OrderSummaryModel.ItemCount) })]
    [MapperIgnoreSource(nameof(Order.Subtotal))]
    [MapperIgnoreSource(nameof(Order.DiscountAmount))]
    [MapperIgnoreSource(nameof(Order.ShippingCost))]
    [MapperIgnoreSource(nameof(Order.Notes))]
    [MapperIgnoreSource(nameof(Order.ShippingAddress))]
    [MapperIgnoreSource(nameof(Order.ShippedAtUtc))]
    [MapperIgnoreSource(nameof(Order.DeliveredAtUtc))]
    [MapperIgnoreSource(nameof(Order.CreatedAtUtc))]
    [MapperIgnoreSource(nameof(Order.UpdatedAtUtc))]
    [MapperIgnoreSource(nameof(Order.IsDeleted))]
    [MapperIgnoreSource(nameof(Order.DeletedAtUtc))]
    public partial OrderSummaryModel ToSummaryModel(Order entity);

    [MapperIgnoreSource(nameof(OrderItem.OrderId))]
    [MapperIgnoreSource(nameof(OrderItem.Order))]
    [MapperIgnoreSource(nameof(OrderItem.Product))]
    public partial OrderItemModel ToItemModel(OrderItem item);

    public partial AddressModel ToAddressModel(Address address);
    public partial IReadOnlyList<OrderSummaryModel> ToSummaryList(IReadOnlyList<Order> orders);
    public partial Address ToAddress(AddressModel model);
}
