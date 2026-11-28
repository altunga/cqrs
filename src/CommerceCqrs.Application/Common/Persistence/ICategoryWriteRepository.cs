using CommerceCqrs.Domain.Entities;

namespace CommerceCqrs.Application.Common.Persistence;

public interface ICategoryWriteRepository : IWriteRepository<Category>
{
    Task<bool> ExistsBySlugAsync(string slug, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> HasProductsAsync(Guid categoryId, CancellationToken cancellationToken = default);
}
