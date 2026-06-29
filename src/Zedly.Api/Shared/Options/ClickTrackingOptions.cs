using System.ComponentModel.DataAnnotations;

namespace Zedly.Api.Shared.Options;

public sealed record ClickTrackingOptions
{
    public const string SectionName = "Consumers:ClickTracking";

    [Required] public int MaxDegreeOfParallelism { get; init; }
}