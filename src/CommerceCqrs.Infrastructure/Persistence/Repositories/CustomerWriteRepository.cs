using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Infrastructure.Persistence.Repositories;

public sealed class CustomerWriteRepository(AppDbContext dbContext)
    : WriteRepository<Customer>(dbContext), ICustomerWriteRepository
{
    public async Task<bool> ExistsByEmailAsync(
        string email,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim();
        return await DbSet.AnyAsync(
            c => EF.Functions.Collate(c.Email, "NOCASE") == normalized && (!excludeId.HasValue || c.Id != excludeId.Value),
            cancellationToken);
    }
}
