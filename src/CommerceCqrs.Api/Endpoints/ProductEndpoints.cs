using CommerceCqrs.Api.Endpoints.Requests;
using CommerceCqrs.Api.Extensions;
using CommerceCqrs.Application.Common.Models;
using CommerceCqrs.Application.Features.Products;
using CommerceCqrs.Application.Features.Products.Commands;
using CommerceCqrs.Application.Features.Products.Models;
using CommerceCqrs.Application.Features.Products.Queries;
using Mediator;

namespace CommerceCqrs.Api.Endpoints;

public sealed class ProductEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        group.MapGet("/", async (
            IMediator mediator,
            CancellationToken cancellationToken,
            int skip = 0,
            int take = 20,
            Guid? categoryId = null,
            string? search = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool? lowStockOnly = null,
            bool? featuredOnly = null,
            string sortBy = "name",
            bool sortDesc = false) =>
        {
            var query = new GetProductsQuery(
                skip,
                take,
                categoryId,
                search,
                minPrice,
                maxPrice,
                lowStockOnly,
                featuredOnly,
                sortBy,
                sortDesc);
            var result = await mediator.Send(query, cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("GetProducts")
        .Produces<PagedResult<ProductModel>>(StatusCodes.Status200OK)
        .ProducesValidationProblem();

        group.MapGet("/low-stock", async (
            IMediator mediator,
            CancellationToken cancellationToken,
            int? threshold = null) =>
        {
            var result = await mediator.Send(new GetLowStockProductsQuery(threshold), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("GetLowStockProducts")
        .Produces<IReadOnlyList<ProductModel>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetProductByIdQuery(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("GetProductById")
        .Produces<ProductModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapGet("/by-sku/{sku}", async (
            string sku,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new FindProductQuery(sku), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("GetProductBySku")
        .Produces<ProductModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", async (
            CreateProductCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);
            return result.ToCreatedHttpResult(p => $"/api/products/{p.Id}");
        })
        .WithName("CreateProduct")
        .Produces<ProductModel>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateProductRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateProductCommand(
                id,
                request.Name,
                request.Description,
                request.Price,
                request.Currency,
                request.StockQuantity,
                request.ReorderLevel,
                request.WeightKg,
                request.IsActive,
                request.IsFeatured,
                request.CategoryId);
            var result = await mediator.Send(command, cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("UpdateProduct")
        .Produces<ProductModel>(StatusCodes.Status200OK)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPatch("/{id:guid}/stock", async (
            Guid id,
            AdjustStockRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new AdjustProductStockCommand(id, request.QuantityDelta, request.Reason),
                cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("AdjustProductStock")
        .Produces<ProductModel>(StatusCodes.Status200OK)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        group.MapDelete("/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new DeleteProductCommand(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("DeleteProduct")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
