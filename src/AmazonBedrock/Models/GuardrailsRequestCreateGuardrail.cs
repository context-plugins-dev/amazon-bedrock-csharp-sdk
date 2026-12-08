using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailsRequestCreateGuardrail
{
    /// <summary>
    /// The name to give the guardrail.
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
    /// The ARN of the KMS key that you use to encrypt the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The tags that you want to attach to the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than once. If this token matches a previous request, Amazon Bedrock ignores the request, but does not return an error. For more information, see Ensuring idempotency in the Amazon S3 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailsRequestCreateGuardrail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && TopicPolicyConfig.ValueEquals(other.TopicPolicyConfig)
            && ContentPolicyConfig.ValueEquals(other.ContentPolicyConfig)
            && WordPolicyConfig.ValueEquals(other.WordPolicyConfig)
            && SensitiveInformationPolicyConfig.ValueEquals(other.SensitiveInformationPolicyConfig)
            && ContextualGroundingPolicyConfig.ValueEquals(other.ContextualGroundingPolicyConfig)
            && AutomatedReasoningPolicyConfig.ValueEquals(other.AutomatedReasoningPolicyConfig)
            && CrossRegionConfig.ValueEquals(other.CrossRegionConfig)
            && BlockedInputMessaging.ValueEquals(other.BlockedInputMessaging)
            && BlockedOutputsMessaging.ValueEquals(other.BlockedOutputsMessaging)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && Tags.ValueEquals(other.Tags)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(TopicPolicyConfig);
        hash.AddValue(ContentPolicyConfig);
        hash.AddValue(WordPolicyConfig);
        hash.AddValue(SensitiveInformationPolicyConfig);
        hash.AddValue(ContextualGroundingPolicyConfig);
        hash.AddValue(AutomatedReasoningPolicyConfig);
        hash.AddValue(CrossRegionConfig);
        hash.AddValue(BlockedInputMessaging);
        hash.AddValue(BlockedOutputsMessaging);
        hash.AddValue(KmsKeyId);
        hash.AddValue(Tags);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
