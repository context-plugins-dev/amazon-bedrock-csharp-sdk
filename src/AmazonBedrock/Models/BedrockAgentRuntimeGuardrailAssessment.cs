using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeGuardrailAssessment
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topicPolicy")]
    public BedrockAgentRuntimeGuardrailTopicPolicyAssessment? TopicPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentPolicy")]
    public BedrockAgentRuntimeGuardrailContentPolicyAssessment? ContentPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wordPolicy")]
    public BedrockAgentRuntimeGuardrailWordPolicyAssessment? WordPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sensitiveInformationPolicy")]
    public BedrockAgentRuntimeGuardrailSensitiveInformationPolicyAssessment? SensitiveInformationPolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
