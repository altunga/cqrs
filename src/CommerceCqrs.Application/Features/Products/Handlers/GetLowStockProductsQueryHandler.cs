using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Application.Features.Products.Queries;

public sealed class GetLowStockProductsQueryHandler
    : IQueryHandler<GetLowStockProductsQuery, Result<IReadOnlyList<ProductModel>>>
{
    private readonly IReadDbContext _readDb;
    private readonly IProductMapper _mapper;

    public GetLowStockProductsQueryHandler(IReadDbContext readDb, IProductMapper mapper)
    {
        _readDb = readDb;
        _mapper = mapper;
    }

    public async ValueTask<Result<IReadOnlyList<ProductModel>>> Handle(
        GetLowStockProductsQuery query,
        CancellationToken cancellationToken)
    {
        var dbQuery = _readDb.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive);

        dbQuery = query.Threshold.HasValue
            ? dbQuery.Where(p => p.StockQuantity <= query.Threshold.Value)
            : dbQuery.Where(p => p.StockQuantity <= p.ReorderLevel);

        var products = await dbQuery
            .OrderBy(p => p.StockQuantity)
            .ThenBy(p => p.Name)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ProductModel>>.Success(_mapper.ToModelList(products));
    }
}
