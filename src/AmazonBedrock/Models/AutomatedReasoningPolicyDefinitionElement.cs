using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AutomatedReasoningPolicyDefinitionElement
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyDefinitionVariable")]
    public AutomatedReasoningPolicyDefinitionVariable? PolicyDefinitionVariable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyDefinitionType")]
    public AutomatedReasoningPolicyDefinitionType? PolicyDefinitionType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyDefinitionRule")]
    public AutomatedReasoningPolicyDefinitionRule? PolicyDefinitionRule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
