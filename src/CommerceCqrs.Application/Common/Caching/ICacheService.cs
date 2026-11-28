namespace CommerceCqrs.Application.Common.Caching;

/// <summary>
/// Abstraction over distributed caching with group-based key invalidation.
/// </summary>
public interface ICacheService
{
    ValueTask<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    ValueTask SetAsync<T>(
        string key,
        string group,
        T value,
        TimeSpan? absoluteExpiration = null,
        TimeSpan? slidingExpiration = null,
        CancellationToken cancellationToken = default);

    ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default);

    ValueTask RemoveGroupAsync(string group, CancellationToken cancellationToken = default);
}
