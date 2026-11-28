using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Application.Features.Products.Queries;

public sealed class FindProductQueryHandler(IReadDbContext readDb, IProductMapper mapper)
    : IQueryHandler<FindProductQuery, Result<ProductModel>>
{
    public async ValueTask<Result<ProductModel>> Handle(
        FindProductQuery query,
        CancellationToken cancellationToken)
    {
        var baseQuery = readDb.Products.Include(p => p.Category);

        var product = query.Lookup switch
        {
            Guid id => await baseQuery.FirstOrDefaultAsync(p => p.Id == id, cancellationToken),
            string sku => await FindBySkuAsync(baseQuery, sku, cancellationToken)
        };

        return product is null
            ? Error.NotFound("Product.NotFound", "The requested product was not found.")
            : mapper.ToModel(product);
    }

    private static Task<Domain.Entities.Product?> FindBySkuAsync(
        IQueryable<Domain.Entities.Product> baseQuery,
        string sku,
        CancellationToken cancellationToken)
    {
        var normalizedSku = sku.Trim().ToUpperInvariant();
        return baseQuery.FirstOrDefaultAsync(p => p.Sku == normalizedSku, cancellationToken);
    }
}
