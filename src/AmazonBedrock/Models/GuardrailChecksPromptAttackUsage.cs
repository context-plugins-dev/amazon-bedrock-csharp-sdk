using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailChecksPromptAttackUsage
{
    /// <summary>
    /// The number of text units consumed by the prompt attack check.
    /// </summary>
    [JsonPropertyName("textUnits")]
    public required int TextUnits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
