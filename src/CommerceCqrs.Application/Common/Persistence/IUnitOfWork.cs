namespace CommerceCqrs.Application.Common.Persistence;

/// <summary>
/// Coordinates persistence of aggregate changes within a single transaction boundary.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
