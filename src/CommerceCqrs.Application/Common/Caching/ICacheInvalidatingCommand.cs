namespace CommerceCqrs.Application.Common.Caching;

/// <summary>
/// Marker interface for commands that invalidate specific cache keys or cache groups upon success.
/// </summary>
public interface ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> CacheKeysToInvalidate => [];
    IReadOnlyCollection<string> CacheGroupsToInvalidate => [];
}
