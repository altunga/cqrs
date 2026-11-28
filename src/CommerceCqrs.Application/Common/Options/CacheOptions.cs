namespace CommerceCqrs.Application.Common.Options;

public sealed class CacheOptions
{
    public const string SectionName = "Caching";

    public bool Enabled { get; set; } = true;
    public TimeSpan DefaultAbsoluteExpiration { get; set; } = TimeSpan.FromMinutes(5);
    public TimeSpan DefaultSlidingExpiration { get; set; } = TimeSpan.FromMinutes(2);
}
