using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailUsage
{
    /// <summary>
    /// The topic policy units processed by the guardrail.
    /// </summary>
    [JsonPropertyName("topicPolicyUnits")]
    public required int TopicPolicyUnits { get; init; }

    /// <summary>
    /// The content policy units processed by the guardrail.
    /// </summary>
    [JsonPropertyName("contentPolicyUnits")]
    public required int ContentPolicyUnits { get; init; }

    /// <summary>
    /// The word policy units processed by the guardrail.
    /// </summary>
    [JsonPropertyName("wordPolicyUnits")]
    public required int WordPolicyUnits { get; init; }

    /// <summary>
    /// The sensitive information policy units processed by the guardrail.
    /// </summary>
    [JsonPropertyName("sensitiveInformationPolicyUnits")]
    public required int SensitiveInformationPolicyUnits { get; init; }

    /// <summary>
    /// The sensitive information policy free units processed by the guardrail.
    /// </summary>
    [JsonPropertyName("sensitiveInformationPolicyFreeUnits")]
    public required int SensitiveInformationPolicyFreeUnits { get; init; }

    /// <summary>
    /// The contextual grounding policy units processed by the guardrail.
    /// </summary>
    [JsonPropertyName("contextualGroundingPolicyUnits")]
    public required int ContextualGroundingPolicyUnits { get; init; }

    /// <summary>
    /// The content policy image units processed by the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentPolicyImageUnits")]
    public int? ContentPolicyImageUnits { get; init; }

    /// <summary>
    /// The number of text units processed by the automated reasoning policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automatedReasoningPolicyUnits")]
    public int? AutomatedReasoningPolicyUnits { get; init; }

    /// <summary>
    /// The number of automated reasoning policies that were processed during the guardrail evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automatedReasoningPolicies")]
    public int? AutomatedReasoningPolicies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
