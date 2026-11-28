namespace CommerceCqrs.Application.Features.Categories.Models;

public sealed record CategorySummaryModel(
    Guid Id,
    string Name,
    string Slug,
    int DisplayOrder,
    bool IsActive);
