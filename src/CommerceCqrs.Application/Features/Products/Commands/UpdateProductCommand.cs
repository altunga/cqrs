using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using Mediator;

namespace CommerceCqrs.Application.Features.Products.Commands;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    int StockQuantity,
    int ReorderLevel,
    decimal WeightKg,
    bool IsActive,
    bool IsFeatured,
    Guid CategoryId)
    : ICommand<Result<ProductModel>>, ICacheInvalidatingCommand
{
    public IReadOnlyCollection<string> CacheGroupsToInvalidate => [CacheGroups.Products, CacheGroups.Analytics];
}
