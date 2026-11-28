namespace CommerceCqrs.Domain.Common;

/// <summary>
/// Closed base entity with a sequential UUIDv7 primary key for index-friendly database inserts.
/// </summary>
public closed class BaseEntity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
}
