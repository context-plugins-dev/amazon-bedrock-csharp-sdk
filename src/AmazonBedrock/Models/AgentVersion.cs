using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentVersion
{
    /// <summary>
    /// The unique identifier of the agent that the version belongs to.
    /// </summary>
    [JsonPropertyName("agentId")]
    public required string AgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the agent that the version belongs to.
    /// </summary>
    [JsonPropertyName("agentName")]
    public required string AgentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the agent that the version belongs to.
    /// </summary>
    [JsonPropertyName("agentArn")]
    public required string AgentArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version number.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The instructions provided to the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instruction")]
    public string? Instruction { get; init; }

    /// <summary>
    /// The status of the agent that the version belongs to.
    /// </summary>
    [JsonPropertyName("agentStatus")]
    public required AgentStatusAmazonBedrockAgentversionsApi AgentStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The foundation model that the version invokes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foundationModel")]
    public string? FoundationModel { get; init; }

    /// <summary>
    /// The description of the version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The number of seconds for which Amazon Bedrock keeps information about a user's conversation with the agent. A user interaction remains active for the amount of time specified. If no conversation occurs during this time, the session expires and Amazon Bedrock deletes any data provided before the timeout.
    /// </summary>
    [JsonPropertyName("idleSessionTTLInSeconds")]
    public required int IdleSessionTtlInSeconds { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role with permissions to invoke API operations on the agent.
    /// </summary>
    [JsonPropertyName("agentResourceRoleArn")]
    public required string AgentResourceRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key that encrypts the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerEncryptionKeyArn")]
    public string? CustomerEncryptionKeyArn { get; init; }

    /// <summary>
    /// The time at which the version was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time at which the version was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// A list of reasons that the API operation on the version failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    /// <summary>
    /// A list of recommended actions to take for the failed API operation on the version to succeed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedActions")]
    public IReadOnlyList<string>? RecommendedActions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptOverrideConfiguration")]
    public PromptOverrideConfiguration? PromptOverrideConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailConfiguration")]
    public BedrockAgentGuardrailConfiguration? GuardrailConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryConfiguration")]
    public MemoryConfiguration? MemoryConfiguration { get; init; }

    /// <summary>
    /// The agent's collaboration settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentCollaboration")]
    public AgentCollaboration? AgentCollaboration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentId.ValueEquals(other.AgentId)
            && AgentName.ValueEquals(other.AgentName)
            && AgentArn.ValueEquals(other.AgentArn)
            && Version.ValueEquals(other.Version)
            && Instruction.ValueEquals(other.Instruction)
            && AgentStatus.ValueEquals(other.AgentStatus)
            && FoundationModel.ValueEquals(other.FoundationModel)
            && Description.ValueEquals(other.Description)
            && IdleSessionTtlInSeconds.ValueEquals(other.IdleSessionTtlInSeconds)
            && AgentResourceRoleArn.ValueEquals(other.AgentResourceRoleArn)
            && CustomerEncryptionKeyArn.ValueEquals(other.CustomerEncryptionKeyArn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && RecommendedActions.ValueEquals(other.RecommendedActions)
            && PromptOverrideConfiguration.ValueEquals(other.PromptOverrideConfiguration)
            && GuardrailConfiguration.ValueEquals(other.GuardrailConfiguration)
            && MemoryConfiguration.ValueEquals(other.MemoryConfiguration)
            && AgentCollaboration.ValueEquals(other.AgentCollaboration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentId);
        hash.AddValue(AgentName);
        hash.AddValue(AgentArn);
        hash.AddValue(Version);
        hash.AddValue(Instruction);
        hash.AddValue(AgentStatus);
        hash.AddValue(FoundationModel);
        hash.AddValue(Description);
        hash.AddValue(IdleSessionTtlInSeconds);
        hash.AddValue(AgentResourceRoleArn);
        hash.AddValue(CustomerEncryptionKeyArn);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(FailureReasons);
        hash.AddValue(RecommendedActions);
        hash.AddValue(PromptOverrideConfiguration);
        hash.AddValue(GuardrailConfiguration);
        hash.AddValue(MemoryConfiguration);
        hash.AddValue(AgentCollaboration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
