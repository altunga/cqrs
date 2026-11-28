using CommerceCqrs.Domain.Enums;

namespace CommerceCqrs.Application.Features.Analytics.Models;

public sealed record OrderStatusBreakdownModel(OrderStatus Status, int OrderCount, decimal Revenue);
