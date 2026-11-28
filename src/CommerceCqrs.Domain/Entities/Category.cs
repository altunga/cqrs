using CommerceCqrs.Domain.Common;

namespace CommerceCqrs.Domain.Entities;

public sealed class Category : AuditableEntity
{
    public string Name { get; set; } = string.Empty;

    public string Slug
    {
        get;
        set => field = value?.Trim().ToLowerInvariant() ?? string.Empty;
    } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = [];
}
