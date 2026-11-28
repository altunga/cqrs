using CommerceCqrs.Domain.Entities;

namespace CommerceCqrs.Application.Common.Persistence;

public interface IProductWriteRepository : IWriteRepository<Product>
{
    Task<bool> ExistsBySkuAsync(string sku, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
}
