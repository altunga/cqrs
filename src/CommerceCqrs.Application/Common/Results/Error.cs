using System.Text.Json.Serialization;

namespace CommerceCqrs.Application.Common.Results;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(NotFoundError), "not_found")]
[JsonDerivedType(typeof(ConflictError), "conflict")]
[JsonDerivedType(typeof(ValidationError), "validation")]
[JsonDerivedType(typeof(FailureError), "failure")]
public closed record Error(string Code, string Message)
{
    public static Error NotFound(string code, string message) => new NotFoundError(code, message);
    public static Error Conflict(string code, string message) => new ConflictError(code, message);
    public static Error Validation(string code, string message) => new ValidationError(code, message);
    public static Error Failure(string code, string message) => new FailureError(code, message);
}
