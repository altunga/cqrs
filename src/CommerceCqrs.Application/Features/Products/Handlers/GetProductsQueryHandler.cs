using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Models;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Application.Features.Products.Queries;

public sealed class GetProductsQueryHandler : IQueryHandler<GetProductsQuery, Result<PagedResult<ProductModel>>>
{
    private readonly IReadDbContext _readDb;
    private readonly IProductMapper _mapper;

    public GetProductsQueryHandler(IReadDbContext readDb, IProductMapper mapper)
    {
        _readDb = readDb;
        _mapper = mapper;
    }

    public async ValueTask<Result<PagedResult<ProductModel>>> Handle(
        GetProductsQuery query,
        CancellationToken cancellationToken)
    {
        var dbQuery = _readDb.Products.Include(p => p.Category).AsQueryable();

        if (query.CategoryId.HasValue)
        {
            dbQuery = dbQuery.Where(p => p.CategoryId == query.CategoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            dbQuery = dbQuery.Where(p =>
                EF.Functions.Like(p.Name, $"%{term}%") ||
                EF.Functions.Like(p.Sku, $"%{term}%") ||
                EF.Functions.Like(p.Description, $"%{term}%"));
        }

        if (query.MinPrice.HasValue)
        {
            dbQuery = dbQuery.Where(p => p.Price >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            dbQuery = dbQuery.Where(p => p.Price <= query.MaxPrice.Value);
        }

        if (query.LowStockOnly == true)
        {
            dbQuery = dbQuery.Where(p => p.StockQuantity <= p.ReorderLevel);
        }

        if (query.FeaturedOnly == true)
        {
            dbQuery = dbQuery.Where(p => p.IsFeatured);
        }

        var totalCount = await dbQuery.CountAsync(cancellationToken);

        dbQuery = (query.SortBy.ToLowerInvariant(), query.SortDesc) switch
        {
            ("price", false) => dbQuery.OrderBy(p => (double)p.Price),
            ("price", true) => dbQuery.OrderByDescending(p => (double)p.Price),
            ("stock", false) => dbQuery.OrderBy(p => p.StockQuantity),
            ("stock", true) => dbQuery.OrderByDescending(p => p.StockQuantity),
            ("created", false) => dbQuery.OrderBy(p => p.CreatedAtUtc),
            ("created", true) => dbQuery.OrderByDescending(p => p.CreatedAtUtc),
            (_, true) => dbQuery.OrderByDescending(p => p.Name),
            _ => dbQuery.OrderBy(p => p.Name)
        };

        var items = await dbQuery
            .Skip(query.Skip)
            .Take(query.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductModel>(_mapper.ToModelList(items), query.Skip, query.Take, totalCount);
    }
}
