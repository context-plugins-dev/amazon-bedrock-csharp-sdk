using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record MemoryStrategyInput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("semanticMemoryStrategy")]
    public SemanticMemoryStrategyInput? SemanticMemoryStrategy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summaryMemoryStrategy")]
    public SummaryMemoryStrategyInput? SummaryMemoryStrategy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userPreferenceMemoryStrategy")]
    public UserPreferenceMemoryStrategyInput? UserPreferenceMemoryStrategy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customMemoryStrategy")]
    public CustomMemoryStrategyInput? CustomMemoryStrategy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("episodicMemoryStrategy")]
    public EpisodicMemoryStrategyInput? EpisodicMemoryStrategy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
