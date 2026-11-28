namespace CommerceCqrs.Application.Features.Categories.Models;

public sealed record CategoryModel(
    Guid Id,
    string Name,
    string Slug,
    string Description,
    int DisplayOrder,
    bool IsActive,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc);
