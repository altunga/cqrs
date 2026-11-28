using CommerceCqrs.Api.Endpoints.Requests;
using CommerceCqrs.Api.Extensions;
using CommerceCqrs.Application.Common.Models;
using CommerceCqrs.Application.Features.Orders;
using CommerceCqrs.Application.Features.Orders.Commands;
using CommerceCqrs.Application.Features.Orders.Models;
using CommerceCqrs.Application.Features.Orders.Queries;
using CommerceCqrs.Domain.Enums;
using Mediator;

namespace CommerceCqrs.Api.Endpoints;

public sealed class OrderEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders")
            .WithTags("Orders");

        group.MapGet("/", async (
            IMediator mediator,
            CancellationToken cancellationToken,
            int skip = 0,
            int take = 20,
            Guid? customerId = null,
            OrderStatus? status = null) =>
        {
            var result = await mediator.Send(new GetOrdersQuery(skip, take, customerId, status), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("GetOrders")
        .Produces<PagedResult<OrderSummaryModel>>(StatusCodes.Status200OK)
        .ProducesValidationProblem();

        group.MapGet("/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetOrderByIdQuery(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("GetOrderById")
        .Produces<OrderModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", async (
            PlaceOrderCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);
            return result.ToCreatedHttpResult(o => $"/api/orders/{o.Id}");
        })
        .WithName("PlaceOrder")
        .Produces<OrderModel>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPatch("/{id:guid}/status", async (
            Guid id,
            UpdateOrderStatusRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new UpdateOrderStatusCommand(id, request.NewStatus), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("UpdateOrderStatus")
        .Produces<OrderModel>(StatusCodes.Status200OK)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
    }
}
