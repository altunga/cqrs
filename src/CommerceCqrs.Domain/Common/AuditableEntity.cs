namespace CommerceCqrs.Domain.Common;

/// <summary>
/// Closed base entity tracking creation, modification, and soft-deletion timestamps.
/// </summary>
public closed class AuditableEntity : BaseEntity, ISoftDeletable
{
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAtUtc { get; set; }

    public void MarkDeleted(DateTimeOffset deletedAtUtc)
    {
        IsDeleted = true;
        DeletedAtUtc = deletedAtUtc;
        UpdatedAtUtc = deletedAtUtc;
    }
}
