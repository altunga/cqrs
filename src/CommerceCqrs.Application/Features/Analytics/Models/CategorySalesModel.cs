namespace CommerceCqrs.Application.Features.Analytics.Models;

public sealed record CategorySalesModel(
    Guid CategoryId,
    string CategoryName,
    int ProductCount,
    int UnitsSold,
    decimal Revenue);
