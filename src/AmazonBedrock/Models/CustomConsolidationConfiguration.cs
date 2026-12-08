using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record CustomConsolidationConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("semanticConsolidationOverride")]
    public SemanticConsolidationOverride? SemanticConsolidationOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summaryConsolidationOverride")]
    public SummaryConsolidationOverride? SummaryConsolidationOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userPreferenceConsolidationOverride")]
    public UserPreferenceConsolidationOverride? UserPreferenceConsolidationOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("episodicConsolidationOverride")]
    public EpisodicConsolidationOverride? EpisodicConsolidationOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
