using CommerceCqrs.Api.Endpoints.Requests;
using CommerceCqrs.Api.Extensions;
using CommerceCqrs.Application.Features.Categories;
using CommerceCqrs.Application.Features.Categories.Commands;
using CommerceCqrs.Application.Features.Categories.Models;
using CommerceCqrs.Application.Features.Categories.Queries;
using Mediator;

namespace CommerceCqrs.Api.Endpoints;

public sealed class CategoryEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/categories")
            .WithTags("Categories");

        group.MapGet("/", async (
            IMediator mediator,
            CancellationToken cancellationToken,
            bool includeInactive = false) =>
        {
            var result = await mediator.Send(new GetCategoriesQuery(includeInactive), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("GetCategories")
        .Produces<IReadOnlyList<CategoryModel>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetCategoryByIdQuery(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("GetCategoryById")
        .Produces<CategoryModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", async (
            CreateCategoryCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);
            return result.ToCreatedHttpResult(c => $"/api/categories/{c.Id}");
        })
        .WithName("CreateCategory")
        .Produces<CategoryModel>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateCategoryRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateCategoryCommand(
                id,
                request.Name,
                request.Slug,
                request.Description,
                request.DisplayOrder,
                request.IsActive);
            var result = await mediator.Send(command, cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("UpdateCategory")
        .Produces<CategoryModel>(StatusCodes.Status200OK)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new DeleteCategoryCommand(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("DeleteCategory")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
