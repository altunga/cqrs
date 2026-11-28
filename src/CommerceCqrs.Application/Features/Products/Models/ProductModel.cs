namespace CommerceCqrs.Application.Features.Products.Models;

public sealed record ProductModel(
    Guid Id,
    string Sku,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    int StockQuantity,
    int ReorderLevel,
    decimal WeightKg,
    bool IsActive,
    bool IsFeatured,
    bool IsLowStock,
    Guid CategoryId,
    string CategoryName,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc);
