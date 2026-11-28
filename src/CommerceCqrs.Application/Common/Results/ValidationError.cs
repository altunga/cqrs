namespace CommerceCqrs.Application.Common.Results;

public sealed record ValidationError(string Code, string Message) : Error(Code, Message);
