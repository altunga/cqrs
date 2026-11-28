using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Models;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Orders.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Application.Features.Orders.Queries;

public sealed class GetOrdersQueryHandler : IQueryHandler<GetOrdersQuery, Result<PagedResult<OrderSummaryModel>>>
{
    private readonly IReadDbContext _readDb;
    private readonly IOrderMapper _mapper;

    public GetOrdersQueryHandler(IReadDbContext readDb, IOrderMapper mapper)
    {
        _readDb = readDb;
        _mapper = mapper;
    }

    public async ValueTask<Result<PagedResult<OrderSummaryModel>>> Handle(
        GetOrdersQuery query,
        CancellationToken cancellationToken)
    {
        var dbQuery = _readDb.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .AsQueryable();

        if (query.CustomerId.HasValue)
        {
            dbQuery = dbQuery.Where(o => o.CustomerId == query.CustomerId.Value);
        }

        if (query.Status.HasValue)
        {
            dbQuery = dbQuery.Where(o => o.Status == query.Status.Value);
        }

        var totalCount = await dbQuery.CountAsync(cancellationToken);

        var orders = await dbQuery
            .OrderByDescending(o => o.OrderedAtUtc)
            .Skip(query.Skip)
            .Take(query.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<OrderSummaryModel>(
            _mapper.ToSummaryList(orders),
            query.Skip,
            query.Take,
            totalCount);
    }
}
