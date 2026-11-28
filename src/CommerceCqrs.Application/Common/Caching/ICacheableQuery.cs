namespace CommerceCqrs.Application.Common.Caching;

/// <summary>
/// Marker interface for queries whose responses are eligible for distributed caching.
/// </summary>
public interface ICacheableQuery
{
    string CacheKey { get; }
    string CacheGroup { get; }
    TimeSpan? AbsoluteExpirationRelativeToNow => null;
    TimeSpan? SlidingExpiration => null;
}
