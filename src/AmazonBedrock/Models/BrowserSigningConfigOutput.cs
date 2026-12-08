using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BrowserSigningConfigOutput
{
    /// <summary>
    /// Indicates whether browser signing is currently enabled for cryptographic agent identification using HTTP message signatures.
    /// </summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
