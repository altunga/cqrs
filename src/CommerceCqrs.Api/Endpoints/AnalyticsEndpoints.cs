using CommerceCqrs.Api.Extensions;
using CommerceCqrs.Application.Features.Analytics;
using CommerceCqrs.Application.Features.Analytics.Models;
using CommerceCqrs.Application.Features.Analytics.Queries;
using Mediator;

namespace CommerceCqrs.Api.Endpoints;

public sealed class AnalyticsEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/analytics")
            .WithTags("Analytics");

        group.MapGet("/dashboard", async (
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetSalesDashboardQuery(), cancellationToken);
            return result.ToHttpResult();
        })
        .WithName("GetSalesDashboard")
        .Produces<SalesDashboardModel>(StatusCodes.Status200OK);
    }
}
