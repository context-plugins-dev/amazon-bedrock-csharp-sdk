using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AutomatedReasoningPolicyBuildResultAssets
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyDefinition")]
    public AutomatedReasoningPolicyDefinition? PolicyDefinition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("qualityReport")]
    public AutomatedReasoningPolicyDefinitionQualityReport? QualityReport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buildLog")]
    public AutomatedReasoningPolicyBuildLog? BuildLog { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generatedTestCases")]
    public AutomatedReasoningPolicyGeneratedTestCases? GeneratedTestCases { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyScenarios")]
    public AutomatedReasoningPolicyScenarios? PolicyScenarios { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetManifest")]
    public AutomatedReasoningPolicyBuildResultAssetManifest? AssetManifest { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("document")]
    public AutomatedReasoningPolicySourceDocument? Document { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fidelityReport")]
    public AutomatedReasoningPolicyFidelityReport? FidelityReport { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
