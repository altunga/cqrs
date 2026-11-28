namespace CommerceCqrs.Application.Common.Results;

public union Outcome<T>(OkValue<T>, Error);
