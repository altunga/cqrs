namespace CommerceCqrs.Api.Endpoints.Requests;

public sealed record UpdateProductRequest(
    string Name,
    string Description,
    decimal Price,
    string Currency,
    int StockQuantity,
    int ReorderLevel,
    decimal WeightKg,
    bool IsActive,
    bool IsFeatured,
    Guid CategoryId);
