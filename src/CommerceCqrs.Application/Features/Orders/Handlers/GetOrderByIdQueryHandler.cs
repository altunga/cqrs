using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Orders.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Application.Features.Orders.Queries;

public sealed class GetOrderByIdQueryHandler : IQueryHandler<GetOrderByIdQuery, Result<OrderModel>>
{
    private readonly IReadDbContext _readDb;
    private readonly IOrderMapper _mapper;

    public GetOrderByIdQueryHandler(IReadDbContext readDb, IOrderMapper mapper)
    {
        _readDb = readDb;
        _mapper = mapper;
    }

    public async ValueTask<Result<OrderModel>> Handle(GetOrderByIdQuery query, CancellationToken cancellationToken)
    {
        var order = await _readDb.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == query.Id, cancellationToken);

        return order is null
            ? Error.NotFound("Order.NotFound", $"Order '{query.Id}' was not found.")
            : _mapper.ToModel(order);
    }
}
