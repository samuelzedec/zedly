using System.ComponentModel.DataAnnotations;

namespace Zedly.Api.Shared.Options;

public sealed record ShortcodeCounter
{
    public const string SectionName = "ShortcodeCounter";

    [Required] public string RedisKey { get; init; } = string.Empty;
    [Required] public long InitialValue { get; init; }
}