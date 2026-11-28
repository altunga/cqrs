using CommerceCqrs.Domain.Entities;

namespace CommerceCqrs.Application.Common.Persistence;

public interface ICustomerWriteRepository : IWriteRepository<Customer>
{
    Task<bool> ExistsByEmailAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
