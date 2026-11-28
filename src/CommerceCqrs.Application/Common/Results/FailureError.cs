namespace CommerceCqrs.Application.Common.Results;

public sealed record FailureError(string Code, string Message) : Error(Code, Message);
