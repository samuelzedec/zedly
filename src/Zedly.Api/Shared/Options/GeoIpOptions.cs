using System.ComponentModel.DataAnnotations;

namespace Zedly.Api.Shared.Options;

public sealed record GeoIpOptions
{
    public const string SectionName = "GeoIp";

    [Required] public string AccountId { get; init; } = string.Empty;
    [Required] public string LicenseKey { get; init; } = string.Empty;
    [Required] public string EditionId { get; init; } = string.Empty;
    [Required] public string DatabasePath { get; init; } = string.Empty;
    [Required] public int UpdateIntervalDays { get; init; }
}