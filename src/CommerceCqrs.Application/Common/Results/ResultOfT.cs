using System.Text.Json.Serialization;

namespace CommerceCqrs.Application.Common.Results;

public sealed class Result<T> : IResult
{
    public bool IsSuccess { get; init; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; init; }
    public Error? Error { get; init; }

    [JsonConstructor]
    public Result(bool isSuccess, T? value, Error? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public Outcome<T> ToOutcome() => IsSuccess ? new OkValue<T>(Value!) : Error!;

    public static Result<T> Success(T value) => new(true, value, null);
    public static Result<T> Failure(Error error) => new(false, default, error);

    public static implicit operator Result<T>(T value) => Success(value);
    public static implicit operator Result<T>(Error error) => Failure(error);
}
