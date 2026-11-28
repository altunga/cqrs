using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Application.Features.Products.Queries;

public sealed class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, Result<ProductModel>>
{
    private readonly IReadDbContext _readDb;
    private readonly IProductMapper _mapper;

    public GetProductByIdQueryHandler(IReadDbContext readDb, IProductMapper mapper)
    {
        _readDb = readDb;
        _mapper = mapper;
    }

    public async ValueTask<Result<ProductModel>> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var product = await _readDb.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == query.Id, cancellationToken);

        return product is null
            ? Error.NotFound("Product.NotFound", $"Product '{query.Id}' was not found.")
            : _mapper.ToModel(product);
    }
}
