namespace CommerceCqrs.Application.Common.Exceptions;

/// <summary>
/// Exception thrown by the Mediator validation pipeline when FluentValidation fails.
/// </summary>
public sealed class AppValidationException : Exception
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public AppValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }
}
