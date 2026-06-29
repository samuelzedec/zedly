namespace Zedly.Api.Shared.Messages;

public sealed record ClickTrackingMessage(
    string Shortcode,
    string? IpAddress,
    string? UserAgent,
    string? Referrer,
    DateTimeOffset ClickedAt,
    string ClickedUrl
);