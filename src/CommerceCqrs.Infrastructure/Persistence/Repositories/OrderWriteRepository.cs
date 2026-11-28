using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Infrastructure.Persistence.Repositories;

public sealed class OrderWriteRepository(AppDbContext dbContext)
    : WriteRepository<Order>(dbContext), IOrderWriteRepository
{
    public async Task<Order?> GetWithItemsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }
}
