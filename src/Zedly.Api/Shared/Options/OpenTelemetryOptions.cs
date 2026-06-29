using System.ComponentModel.DataAnnotations;

namespace Zedly.Api.Shared.Options;

public sealed record OpenTelemetryOptions
{
    public const string SectionName = "OpenTelemetry";

    [Required] public string ServiceName { get; init; } = string.Empty;
    [Required] public string ServiceVersion { get; init; } = string.Empty;
    [Required] public string Endpoint { get; init; } = string.Empty;
}