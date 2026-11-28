using CommerceCqrs.Domain.Common;
using CommerceCqrs.Domain.Enums;
using CommerceCqrs.Domain.ValueObjects;

namespace CommerceCqrs.Domain.Entities;

public sealed class Customer : AuditableEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public string Email
    {
        get;
        set => field = value?.Trim().ToLowerInvariant() ?? string.Empty;
    } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public CustomerTier Tier { get; set; } = CustomerTier.Standard;
    public bool IsActive { get; set; } = true;
    public Address ShippingAddress { get; set; } = new();

    public ICollection<Order> Orders { get; set; } = [];

    public string FullName => $"{FirstName} {LastName}";

    /// <summary>
    /// Returns the loyalty discount percentage rate based on customer tier.
    /// </summary>
    public decimal GetDiscountRate() => Tier switch
    {
        CustomerTier.Platinum => 0.15m,
        CustomerTier.Gold => 0.10m,
        CustomerTier.Silver => 0.05m,
        _ => 0.00m
    };
}
