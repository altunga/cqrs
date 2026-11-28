using CommerceCqrs.Domain.Entities;

namespace CommerceCqrs.Application.Common.Persistence;

public interface IOrderWriteRepository : IWriteRepository<Order>
{
    Task<Order?> GetWithItemsByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
