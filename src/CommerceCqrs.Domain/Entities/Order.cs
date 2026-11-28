using CommerceCqrs.Domain.Common;
using CommerceCqrs.Domain.Enums;
using CommerceCqrs.Domain.Exceptions;
using CommerceCqrs.Domain.ValueObjects;

namespace CommerceCqrs.Domain.Entities;

public sealed class Order : AuditableEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal TotalAmount { get; set; }

    public string Currency
    {
        get;
        set => field = value?.Trim().ToUpperInvariant() ?? string.Empty;
    } = "USD";

    public string? Notes { get; set; }
    public Address ShippingAddress { get; set; } = new();
    public DateTimeOffset OrderedAtUtc { get; set; }
    public DateTimeOffset? ShippedAtUtc { get; set; }
    public DateTimeOffset? DeliveredAtUtc { get; set; }

    public Customer Customer { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = [];

    /// <summary>
    /// Computes subtotal, discount, shipping, and grand total from line items.
    /// </summary>
    public void RecalculateTotals(decimal discountRate, decimal freeShippingThreshold = 150m, decimal flatShippingFee = 12.99m)
    {
        Subtotal = decimal.Round(Items.Sum(i => i.LineTotal), 2, MidpointRounding.AwayFromZero);
        DiscountAmount = decimal.Round(Subtotal * discountRate, 2, MidpointRounding.AwayFromZero);
        var discountedSubtotal = Subtotal - DiscountAmount;
        ShippingCost = discountedSubtotal >= freeShippingThreshold || discountedSubtotal == 0m
            ? 0m
            : flatShippingFee;
        TotalAmount = decimal.Round(discountedSubtotal + ShippingCost, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Transitions order status while enforcing valid state machine transitions.
    /// </summary>
    public void TransitionStatus(OrderStatus newStatus, DateTimeOffset timestamp)
    {
        if (Status == newStatus)
        {
            return;
        }

        var isValid = (Status, newStatus) switch
        {
            (OrderStatus.Pending, OrderStatus.Confirmed) => true,
            (OrderStatus.Pending, OrderStatus.Cancelled) => true,
            (OrderStatus.Confirmed, OrderStatus.Shipped) => true,
            (OrderStatus.Confirmed, OrderStatus.Cancelled) => true,
            (OrderStatus.Shipped, OrderStatus.Delivered) => true,
            _ => false
        };

        if (!isValid)
        {
            throw new DomainException($"Cannot transition order '{OrderNumber}' from {Status} to {newStatus}.");
        }

        Status = newStatus;
        if (newStatus == OrderStatus.Shipped)
        {
            ShippedAtUtc = timestamp;
        }
        else if (newStatus == OrderStatus.Delivered)
        {
            DeliveredAtUtc = timestamp;
        }
    }
}
