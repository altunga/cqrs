using System.Diagnostics;
using CommerceCqrs.Application.Common.Results;
using Mediator;
using Microsoft.Extensions.Logging;

namespace CommerceCqrs.Application.Common.Behaviors;

public sealed partial class LoggingPipelineBehavior<TMessage, TResponse>(
    ILogger<LoggingPipelineBehavior<TMessage, TResponse>> logger)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        var messageName = typeof(TMessage).Name;
        LogHandling(logger, messageName);

        var startTimestamp = Stopwatch.GetTimestamp();
        try
        {
            var response = await next(message, cancellationToken);
            var elapsedMs = Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;

            if (response is IResult { IsFailure: true, Error: not null } failureResult)
            {
                LogHandledWithFailure(
                    logger,
                    messageName,
                    elapsedMs,
                    failureResult.Error.Code,
                    failureResult.Error.Message);
            }
            else if (elapsedMs > 500)
            {
                LogSlowRequest(logger, messageName, elapsedMs);
            }
            else
            {
                LogHandled(logger, messageName, elapsedMs);
            }

            return response;
        }
        catch (Exception ex)
        {
            var elapsedMs = Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;
            LogException(logger, ex, messageName, elapsedMs);
            throw;
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Handling Mediator message {MessageName}")]
    private static partial void LogHandling(ILogger logger, string messageName);

    [LoggerMessage(Level = LogLevel.Information, Message = "Handled {MessageName} in {ElapsedMs:F2} ms")]
    private static partial void LogHandled(ILogger logger, string messageName, double elapsedMs);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Slow Mediator message {MessageName} completed in {ElapsedMs:F2} ms")]
    private static partial void LogSlowRequest(ILogger logger, string messageName, double elapsedMs);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Handled {MessageName} with failure in {ElapsedMs:F2} ms [{ErrorCode}: {ErrorMessage}]")]
    private static partial void LogHandledWithFailure(ILogger logger, string messageName, double elapsedMs, string errorCode, string errorMessage);

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception processing {MessageName} after {ElapsedMs:F2} ms")]
    private static partial void LogException(ILogger logger, Exception exception, string messageName, double elapsedMs);
}
