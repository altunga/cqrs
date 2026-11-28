namespace CommerceCqrs.Application.Common.Results;

public sealed record ConflictError(string Code, string Message) : Error(Code, Message);
