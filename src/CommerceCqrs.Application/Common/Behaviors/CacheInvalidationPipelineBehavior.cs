using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using Mediator;
using Microsoft.Extensions.Logging;

namespace CommerceCqrs.Application.Common.Behaviors;

public sealed partial class CacheInvalidationPipelineBehavior<TMessage, TResponse>(
    ICacheService cacheService,
    ILogger<CacheInvalidationPipelineBehavior<TMessage, TResponse>> logger)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        if (message is not ICacheInvalidatingCommand invalidating)
        {
            return await next(message, cancellationToken);
        }

        var response = await next(message, cancellationToken);
        if (response is IResult { IsFailure: true })
        {
            return response;
        }

        foreach (var key in invalidating.CacheKeysToInvalidate)
        {
            await cacheService.RemoveAsync(key, cancellationToken);
            LogKeyInvalidated(logger, key, typeof(TMessage).Name);
        }

        foreach (var group in invalidating.CacheGroupsToInvalidate)
        {
            await cacheService.RemoveGroupAsync(group, cancellationToken);
            LogGroupInvalidated(logger, group, typeof(TMessage).Name);
        }

        return response;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Invalidated cache key '{CacheKey}' triggered by {CommandName}")]
    private static partial void LogKeyInvalidated(ILogger logger, string cacheKey, string commandName);

    [LoggerMessage(Level = LogLevel.Information, Message = "Invalidated cache group '{CacheGroup}' triggered by {CommandName}")]
    private static partial void LogGroupInvalidated(ILogger logger, string cacheGroup, string commandName);
}
