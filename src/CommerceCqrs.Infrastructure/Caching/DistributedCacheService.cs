using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;
using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Options;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;

namespace CommerceCqrs.Infrastructure.Caching;

/// <summary>
/// Distributed cache service backed by IDistributedCache (configured with AddDistributedMemoryCache)
/// supporting group-level invalidation for CQRS commands.
/// </summary>
public sealed class DistributedCacheService(
    IDistributedCache distributedCache,
    IOptions<CacheOptions> options)
    : ICacheService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly CacheOptions _options = options.Value;
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> _groupKeys =
        new(StringComparer.Ordinal);

    public async ValueTask<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var bytes = await distributedCache.GetAsync(key, cancellationToken);
        if (bytes is null || bytes.Length == 0)
        {
            return default;
        }

        return JsonSerializer.Deserialize<T>(bytes, SerializerOptions);
    }

    public async ValueTask SetAsync<T>(
        string key,
        string group,
        T value,
        TimeSpan? absoluteExpiration = null,
        TimeSpan? slidingExpiration = null,
        CancellationToken cancellationToken = default)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(value, SerializerOptions);

        var entryOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = absoluteExpiration ?? _options.DefaultAbsoluteExpiration,
            SlidingExpiration = slidingExpiration ?? _options.DefaultSlidingExpiration
        };

        await distributedCache.SetAsync(key, bytes, entryOptions, cancellationToken);

        var keys = _groupKeys.GetOrAdd(group, _ => new ConcurrentDictionary<string, byte>(StringComparer.Ordinal));
        keys.TryAdd(key, 0);
    }

    public async ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await distributedCache.RemoveAsync(key, cancellationToken);

        foreach (var group in _groupKeys.Values)
        {
            group.TryRemove(key, out _);
        }
    }

    public async ValueTask RemoveGroupAsync(string group, CancellationToken cancellationToken = default)
    {
        if (!_groupKeys.TryRemove(group, out var keys))
        {
            return;
        }

        foreach (var key in keys.Keys)
        {
            await distributedCache.RemoveAsync(key, cancellationToken);
        }
    }
}
