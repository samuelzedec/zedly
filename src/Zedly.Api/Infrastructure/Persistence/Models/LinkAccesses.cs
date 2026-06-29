namespace Zedly.Api.Infrastructure.Persistence.Models;

public sealed class LinkAccesses
{
    public Guid Id { get; } = Guid.CreateVersion7();
    public string Shortcode { get; init; } = string.Empty;
    public string? Referrer { get; init; }
    public string? UserAgent { get; init; }
    public string? IpAddress { get; init; }
    public string? DeviceType { get; set; }
    public string? OS { get; set; }
    public string? Browser { get; set; }
    public string? GeoCountry { get; set; }
    public string? GeoCity { get; set; }
    public string? ClickedUrl { get; set; }
    public DateTimeOffset ProcessedAt { get; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ClickedAt { get; init; }

    public Link Link { get; init; } = null!;
}