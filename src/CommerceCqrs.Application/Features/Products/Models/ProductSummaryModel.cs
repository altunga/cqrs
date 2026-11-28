namespace CommerceCqrs.Application.Features.Products.Models;

public sealed record ProductSummaryModel(
    Guid Id,
    string Sku,
    string Name,
    decimal Price,
    string Currency,
    int StockQuantity,
    bool IsLowStock,
    bool IsFeatured,
    bool IsActive);
