using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Infrastructure.Persistence.Repositories;

public sealed class CategoryWriteRepository(AppDbContext dbContext)
    : WriteRepository<Category>(dbContext), ICategoryWriteRepository
{
    public async Task<bool> ExistsBySlugAsync(
        string slug,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(
            c => c.Slug == slug && (!excludeId.HasValue || c.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task<bool> HasProductsAsync(Guid categoryId, CancellationToken cancellationToken = default)
        => await DbContext.Products.AnyAsync(p => p.CategoryId == categoryId, cancellationToken);
}
