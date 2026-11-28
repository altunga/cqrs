using CommerceCqrs.Api.Endpoints.Requests;
using CommerceCqrs.Api.Extensions;
using CommerceCqrs.Application.Common.Models;
using CommerceCqrs.Application.Features.Customers;
using CommerceCqrs.Application.Features.Customers.Commands;
using CommerceCqrs.Application.Features.Customers.Models;
using CommerceCqrs.Application.Features.Customers.Queries;
using CommerceCqrs.Domain.Enums;
using Mediator;

namespace CommerceCqrs.Api.Endpoints;

public sealed class CustomerEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customers")
            .WithTags("Customers");

        group.MapGet("/", async (
            IMediator mediator,
            CancellationToken cancellationToken,
            int skip = 0,
            int take = 20,
            CustomerTier? tier = null,
            string? search = null) =>
        {
            var result = await mediator.Send(new GetCustomersQuery(skip, take, tier, search), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("GetCustomers")
        .Produces<PagedResult<CustomerModel>>(StatusCodes.Status200OK)
        .ProducesValidationProblem();

        group.MapGet("/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetCustomerByIdQuery(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("GetCustomerById")
        .Produces<CustomerModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", async (
            CreateCustomerCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);
            return result.ToCreatedHttpResult(c => $"/api/customers/{c.Id}");
        })
        .WithName("CreateCustomer")
        .Produces<CustomerModel>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateCustomerRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateCustomerCommand(
                id,
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber,
                request.Tier,
                request.IsActive,
                request.ShippingAddress);
            var result = await mediator.Send(command, cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("UpdateCustomer")
        .Produces<CustomerModel>(StatusCodes.Status200OK)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new DeleteCustomerCommand(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("DeleteCustomer")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
