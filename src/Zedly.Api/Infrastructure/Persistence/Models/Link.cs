namespace Zedly.Api.Infrastructure.Persistence.Models;

public sealed class Link
{
    public string Shortcode { get; init; } = string.Empty;
    public string OriginalUrl { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;

    public ICollection<LinkAccesses> Accesses { get; init; } = [];
}