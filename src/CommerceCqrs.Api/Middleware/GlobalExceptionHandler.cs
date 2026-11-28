using CommerceCqrs.Application.Common.Exceptions;
using CommerceCqrs.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CommerceCqrs.Api.Middleware;

public sealed partial class GlobalExceptionHandler(
    IHostEnvironment environment,
    ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case AppValidationException validationException:
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                var validationDetails = new HttpValidationProblemDetails(validationException.Errors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation Failed",
                    Detail = validationException.Message,
                    Instance = httpContext.Request.Path
                };
                await httpContext.Response.WriteAsJsonAsync(validationDetails, cancellationToken);
                return true;

            case DomainException domainException:
                httpContext.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                var domainDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status422UnprocessableEntity,
                    Title = "Business Rule Violation",
                    Detail = domainException.Message,
                    Instance = httpContext.Request.Path
                };
                await httpContext.Response.WriteAsJsonAsync(domainDetails, cancellationToken);
                return true;

            default:
                LogUnhandledException(logger, exception, httpContext.Request.Path);
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                var serverDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Internal Server Error",
                    Detail = environment.IsDevelopment()
                        ? exception.Message
                        : "An unexpected error occurred while processing the request.",
                    Instance = httpContext.Request.Path
                };
                await httpContext.Response.WriteAsJsonAsync(serverDetails, cancellationToken);
                return true;
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception for request path {Path}")]
    private static partial void LogUnhandledException(ILogger logger, Exception exception, string path);
}
