using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record CustomConsolidationConfigurationInput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("semanticConsolidationOverride")]
    public SemanticOverrideConsolidationConfigurationInput? SemanticConsolidationOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summaryConsolidationOverride")]
    public SummaryOverrideConsolidationConfigurationInput? SummaryConsolidationOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userPreferenceConsolidationOverride")]
    public UserPreferenceOverrideConsolidationConfigurationInput? UserPreferenceConsolidationOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("episodicConsolidationOverride")]
    public EpisodicOverrideConsolidationConfigurationInput? EpisodicConsolidationOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
