using CommerceCqrs.Domain.Common;
using CommerceCqrs.Domain.Exceptions;

namespace CommerceCqrs.Domain.Entities;

public sealed class Product : AuditableEntity
{
    public string Sku
    {
        get;
        set => field = value?.Trim().ToUpperInvariant() ?? string.Empty;
    } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public string Currency
    {
        get;
        set => field = value?.Trim().ToUpperInvariant() ?? string.Empty;
    } = "USD";
    public int StockQuantity { get; set; }
    public int ReorderLevel { get; set; } = 10;
    public decimal WeightKg { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }
    public Guid CategoryId { get; set; }

    public Category Category { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = [];

    public bool IsLowStock => StockQuantity <= ReorderLevel;

    /// <summary>
    /// Adjusts stock quantity by a positive or negative delta, enforcing non-negative inventory.
    /// </summary>
    public void AdjustStock(int delta)
    {
        var nextQuantity = StockQuantity + delta;
        if (nextQuantity < 0)
        {
            throw new DomainException(
                $"Insufficient stock for product '{Sku}'. Available: {StockQuantity}, requested change: {delta}.");
        }

        StockQuantity = nextQuantity;
    }
}
