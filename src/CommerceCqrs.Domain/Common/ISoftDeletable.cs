namespace CommerceCqrs.Domain.Common;

/// <summary>
/// Contract for entities supporting soft deletion.
/// </summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
    DateTimeOffset? DeletedAtUtc { get; set; }

    void MarkDeleted(DateTimeOffset deletedAtUtc);
}
