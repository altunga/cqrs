using CommerceCqrs.Domain.Enums;

namespace CommerceCqrs.Api.Endpoints.Requests;

public sealed record UpdateOrderStatusRequest(OrderStatus NewStatus);
