using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Infrastructure.Persistence.Repositories;

public sealed class ProductWriteRepository(AppDbContext dbContext)
    : WriteRepository<Product>(dbContext), IProductWriteRepository
{
    public async Task<bool> ExistsBySkuAsync(
        string sku,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(
            p => p.Sku == sku && (!excludeId.HasValue || p.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        var idList = ids.Distinct().ToList();
        return await DbSet
            .Where(p => idList.Contains(p.Id))
            .ToListAsync(cancellationToken);
    }
}
