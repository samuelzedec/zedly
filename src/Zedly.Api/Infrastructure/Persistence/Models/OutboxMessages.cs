namespace Zedly.Api.Infrastructure.Persistence.Models;

public sealed class OutboxMessages
{
    public Guid Id { get; } = Guid.CreateVersion7();
    public string Type { get; init; } = string.Empty;
    public string Payload { get; init; } = string.Empty;
    public DateTimeOffset OccurredOn { get; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ProcessedOn { get; set; }
    public string? Error { get; set; }
}