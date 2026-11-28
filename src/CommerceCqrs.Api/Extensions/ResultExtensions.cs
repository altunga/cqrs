using CommerceCqrs.Application.Common.Results;
using HttpResult = Microsoft.AspNetCore.Http.IResult;

namespace CommerceCqrs.Api.Extensions;

public static class ResultExtensions
{
    extension<T>(Result<T> result)
    {
        public HttpResult ToHttpResult() => result.ToOutcome() switch
        {
            OkValue<T>(var value) => TypedResults.Ok(value),
            Error error => MapError(error)
        };

        public HttpResult ToCreatedHttpResult(Func<T, string> locationFactory) => result.ToOutcome() switch
        {
            OkValue<T>({ } value) => TypedResults.Created(locationFactory(value), value),
            OkValue<T> => TypedResults.NoContent(),
            Error error => MapError(error)
        };
    }

    extension(Result result)
    {
        public HttpResult ToHttpResult() => result.IsSuccess
            ? TypedResults.NoContent()
            : MapError(result.Error!);
    }

    // Exhaustive switch over the closed Error hierarchy (no fallback branch required)
    private static Microsoft.AspNetCore.Http.HttpResults.ProblemHttpResult MapError(Error error)
    {
        var statusCode = error switch
        {
            NotFoundError => StatusCodes.Status404NotFound,
            ConflictError => StatusCodes.Status409Conflict,
            ValidationError => StatusCodes.Status400BadRequest,
            FailureError => StatusCodes.Status500InternalServerError
        };

        return TypedResults.Problem(
            title: error.Code,
            detail: error.Message,
            statusCode: statusCode);
    }
}
