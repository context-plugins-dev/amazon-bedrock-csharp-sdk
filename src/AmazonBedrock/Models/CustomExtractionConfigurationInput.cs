using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record CustomExtractionConfigurationInput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("semanticExtractionOverride")]
    public SemanticOverrideExtractionConfigurationInput? SemanticExtractionOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userPreferenceExtractionOverride")]
    public UserPreferenceOverrideExtractionConfigurationInput? UserPreferenceExtractionOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("episodicExtractionOverride")]
    public EpisodicOverrideExtractionConfigurationInput? EpisodicExtractionOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
