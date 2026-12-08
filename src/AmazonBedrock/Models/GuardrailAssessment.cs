using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailAssessment
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topicPolicy")]
    public GuardrailTopicPolicyAssessment? TopicPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentPolicy")]
    public GuardrailContentPolicyAssessment? ContentPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wordPolicy")]
    public GuardrailWordPolicyAssessment? WordPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sensitiveInformationPolicy")]
    public GuardrailSensitiveInformationPolicyAssessment? SensitiveInformationPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contextualGroundingPolicy")]
    public GuardrailContextualGroundingPolicyAssessment? ContextualGroundingPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automatedReasoningPolicy")]
    public GuardrailAutomatedReasoningPolicyAssessment? AutomatedReasoningPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invocationMetrics")]
    public GuardrailInvocationMetrics? InvocationMetrics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appliedGuardrailDetails")]
    public AppliedGuardrailDetails? AppliedGuardrailDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
