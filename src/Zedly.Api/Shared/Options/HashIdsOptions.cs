using System.ComponentModel.DataAnnotations;

namespace Zedly.Api.Shared.Options;

public sealed record HashIdsOptions
{
    public const string SectionName = "HashIds";

    [Required] public string Salt { get; init; } = string.Empty;
    [Required] public int MinHashLength { get; init; }
}