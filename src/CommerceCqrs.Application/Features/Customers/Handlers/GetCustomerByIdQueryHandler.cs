using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Customers.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Application.Features.Customers.Queries;

public sealed class GetCustomerByIdQueryHandler : IQueryHandler<GetCustomerByIdQuery, Result<CustomerModel>>
{
    private readonly IReadDbContext _readDb;
    private readonly ICustomerMapper _mapper;

    public GetCustomerByIdQueryHandler(IReadDbContext readDb, ICustomerMapper mapper)
    {
        _readDb = readDb;
        _mapper = mapper;
    }

    public async ValueTask<Result<CustomerModel>> Handle(
        GetCustomerByIdQuery query,
        CancellationToken cancellationToken)
    {
        var customer = await _readDb.Customers
            .FirstOrDefaultAsync(c => c.Id == query.Id, cancellationToken);

        return customer is null
            ? Error.NotFound("Customer.NotFound", $"Customer '{query.Id}' was not found.")
            : _mapper.ToModel(customer);
    }
}
