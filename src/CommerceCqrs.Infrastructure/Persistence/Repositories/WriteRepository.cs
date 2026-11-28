using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Infrastructure.Persistence.Repositories;

public class WriteRepository<TEntity>(AppDbContext dbContext) : IWriteRepository<TEntity>
    where TEntity : BaseEntity
{
    protected AppDbContext DbContext { get; } = dbContext;
    protected DbSet<TEntity> DbSet { get; } = dbContext.Set<TEntity>();

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await DbSet.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        => await DbSet.AddAsync(entity, cancellationToken);

    public virtual void Update(TEntity entity) => DbSet.Update(entity);

    public virtual void Remove(TEntity entity) => DbSet.Remove(entity);
}
