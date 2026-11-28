using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Options;
using CommerceCqrs.Application.Common.Results;
using Mediator;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CommerceCqrs.Application.Common.Behaviors;

public sealed partial class CachingPipelineBehavior<TMessage, TResponse>(
    ICacheService cacheService,
    IOptions<CacheOptions> cacheOptions,
    ILogger<CachingPipelineBehavior<TMessage, TResponse>> logger)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    private readonly CacheOptions _cacheOptions = cacheOptions.Value;

    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_cacheOptions.Enabled || message is not ICacheableQuery cacheableQuery)
        {
            return await next(message, cancellationToken);
        }

        var cachedResponse = await cacheService.GetAsync<TResponse>(cacheableQuery.CacheKey, cancellationToken);
        if (cachedResponse is not null)
        {
            LogCacheHit(logger, cacheableQuery.CacheKey, cacheableQuery.CacheGroup);
            return cachedResponse;
        }

        LogCacheMiss(logger, cacheableQuery.CacheKey, cacheableQuery.CacheGroup);
        var response = await next(message, cancellationToken);

        if (response is not null && response is not IResult { IsFailure: true })
        {
            await cacheService.SetAsync(
                cacheableQuery.CacheKey,
                cacheableQuery.CacheGroup,
                response,
                cacheableQuery.AbsoluteExpirationRelativeToNow,
                cacheableQuery.SlidingExpiration,
                cancellationToken);
        }

        return response;
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "Distributed cache HIT for key '{CacheKey}' (group '{CacheGroup}')")]
    private static partial void LogCacheHit(ILogger logger, string cacheKey, string cacheGroup);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Distributed cache MISS for key '{CacheKey}' (group '{CacheGroup}')")]
    private static partial void LogCacheMiss(ILogger logger, string cacheKey, string cacheGroup);
}
