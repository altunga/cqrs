using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Models;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Customers.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Application.Features.Customers.Queries;

public sealed class GetCustomersQueryHandler : IQueryHandler<GetCustomersQuery, Result<PagedResult<CustomerModel>>>
{
    private readonly IReadDbContext _readDb;
    private readonly ICustomerMapper _mapper;

    public GetCustomersQueryHandler(IReadDbContext readDb, ICustomerMapper mapper)
    {
        _readDb = readDb;
        _mapper = mapper;
    }

    public async ValueTask<Result<PagedResult<CustomerModel>>> Handle(
        GetCustomersQuery query,
        CancellationToken cancellationToken)
    {
        var dbQuery = _readDb.Customers.AsQueryable();

        if (query.Tier.HasValue)
        {
            dbQuery = dbQuery.Where(c => c.Tier == query.Tier.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            dbQuery = dbQuery.Where(c =>
                EF.Functions.Like(c.FirstName, $"%{term}%") ||
                EF.Functions.Like(c.LastName, $"%{term}%") ||
                EF.Functions.Like(c.Email, $"%{term}%"));
        }

        var totalCount = await dbQuery.CountAsync(cancellationToken);

        var customers = await dbQuery
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .Skip(query.Skip)
            .Take(query.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<CustomerModel>(_mapper.ToModelList(customers), query.Skip, query.Take, totalCount);
    }
}
