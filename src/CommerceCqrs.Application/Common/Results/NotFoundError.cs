namespace CommerceCqrs.Application.Common.Results;

public sealed record NotFoundError(string Code, string Message) : Error(Code, Message);
