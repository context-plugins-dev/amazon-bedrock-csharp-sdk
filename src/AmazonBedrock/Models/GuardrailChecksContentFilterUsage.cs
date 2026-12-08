using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailChecksContentFilterUsage
{
    /// <summary>
    /// The number of text units consumed by the content filter check.
    /// </summary>
    [JsonPropertyName("textUnits")]
    public required int TextUnits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
