namespace CommerceCqrs.Application.Features.Analytics.Models;

public sealed record TopProductModel(
    Guid ProductId,
    string Sku,
    string Name,
    int UnitsSold,
    decimal Revenue);
