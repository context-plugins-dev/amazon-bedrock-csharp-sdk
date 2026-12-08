using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailsRequestUpdateGuardrail
{
    /// <summary>
    /// A name for the guardrail.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topicPolicyConfig")]
    public GuardrailTopicPolicyConfig? TopicPolicyConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentPolicyConfig")]
    public GuardrailContentPolicyConfig? ContentPolicyConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wordPolicyConfig")]
    public GuardrailWordPolicyConfig? WordPolicyConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sensitiveInformationPolicyConfig")]
    public GuardrailSensitiveInformationPolicyConfig? SensitiveInformationPolicyConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contextualGroundingPolicyConfig")]
    public GuardrailContextualGroundingPolicyConfig? ContextualGroundingPolicyConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automatedReasoningPolicyConfig")]
    public GuardrailAutomatedReasoningPolicyConfig? AutomatedReasoningPolicyConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crossRegionConfig")]
    public GuardrailCrossRegionConfig? CrossRegionConfig { get; init; }

    /// <summary>
    /// The message to return when the guardrail blocks a prompt.
    /// </summary>
    [JsonPropertyName("blockedInputMessaging")]
    public required string BlockedInputMessaging
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The message to return when the guardrail blocks a model response.
    /// </summary>
    [JsonPropertyName("blockedOutputsMessaging")]
    public required string BlockedOutputsMessaging
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the KMS key with which to encrypt the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyId")]
    public string? KmsKeyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
