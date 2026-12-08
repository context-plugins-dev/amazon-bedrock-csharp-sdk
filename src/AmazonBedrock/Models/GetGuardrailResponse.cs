using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetGuardrailResponse
{
    /// <summary>
    /// The name of the guardrail.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The unique identifier of the guardrail.
    /// </summary>
    [JsonPropertyName("guardrailId")]
    public required string GuardrailId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the guardrail.
    /// </summary>
    [JsonPropertyName("guardrailArn")]
    public required string GuardrailArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the guardrail.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the guardrail.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockGuardrailsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topicPolicy")]
    public GuardrailTopicPolicy? TopicPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentPolicy")]
    public GuardrailContentPolicy? ContentPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wordPolicy")]
    public GuardrailWordPolicy? WordPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sensitiveInformationPolicy")]
    public GuardrailSensitiveInformationPolicy? SensitiveInformationPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contextualGroundingPolicy")]
    public GuardrailContextualGroundingPolicy? ContextualGroundingPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automatedReasoningPolicy")]
    public GuardrailAutomatedReasoningPolicy? AutomatedReasoningPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crossRegionDetails")]
    public GuardrailCrossRegionDetails? CrossRegionDetails { get; init; }

    /// <summary>
    /// The date and time at which the guardrail was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The date and time at which the guardrail was updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Appears if the status is FAILED. A list of reasons for why the guardrail failed to be created, updated, versioned, or deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReasons")]
    public IReadOnlyList<string>? StatusReasons { get; init; }

    /// <summary>
    /// Appears if the status of the guardrail is FAILED. A list of recommendations to carry out before retrying the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureRecommendations")]
    public IReadOnlyList<string>? FailureRecommendations { get; init; }

    /// <summary>
    /// The message that the guardrail returns when it blocks a prompt.
    /// </summary>
    [JsonPropertyName("blockedInputMessaging")]
    public required string BlockedInputMessaging
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The message that the guardrail returns when it blocks a model response.
    /// </summary>
    [JsonPropertyName("blockedOutputsMessaging")]
    public required string BlockedOutputsMessaging
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the KMS key that encrypts the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetGuardrailResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && GuardrailId.ValueEquals(other.GuardrailId)
            && GuardrailArn.ValueEquals(other.GuardrailArn)
            && Version.ValueEquals(other.Version)
            && Status.ValueEquals(other.Status)
            && TopicPolicy.ValueEquals(other.TopicPolicy)
            && ContentPolicy.ValueEquals(other.ContentPolicy)
            && WordPolicy.ValueEquals(other.WordPolicy)
            && SensitiveInformationPolicy.ValueEquals(other.SensitiveInformationPolicy)
            && ContextualGroundingPolicy.ValueEquals(other.ContextualGroundingPolicy)
            && AutomatedReasoningPolicy.ValueEquals(other.AutomatedReasoningPolicy)
            && CrossRegionDetails.ValueEquals(other.CrossRegionDetails)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && StatusReasons.ValueEquals(other.StatusReasons)
            && FailureRecommendations.ValueEquals(other.FailureRecommendations)
            && BlockedInputMessaging.ValueEquals(other.BlockedInputMessaging)
            && BlockedOutputsMessaging.ValueEquals(other.BlockedOutputsMessaging)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(GuardrailId);
        hash.AddValue(GuardrailArn);
        hash.AddValue(Version);
        hash.AddValue(Status);
        hash.AddValue(TopicPolicy);
        hash.AddValue(ContentPolicy);
        hash.AddValue(WordPolicy);
        hash.AddValue(SensitiveInformationPolicy);
        hash.AddValue(ContextualGroundingPolicy);
        hash.AddValue(AutomatedReasoningPolicy);
        hash.AddValue(CrossRegionDetails);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(StatusReasons);
        hash.AddValue(FailureRecommendations);
        hash.AddValue(BlockedInputMessaging);
        hash.AddValue(BlockedOutputsMessaging);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
