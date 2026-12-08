using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record Agent
{
    /// <summary>
    /// The unique identifier of the agent.
    /// </summary>
    [JsonPropertyName("agentId")]
    public required string AgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the agent.
    /// </summary>
    [JsonPropertyName("agentName")]
    public required string AgentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the agent.
    /// </summary>
    [JsonPropertyName("agentArn")]
    public required string AgentArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the agent.
    /// </summary>
    [JsonPropertyName("agentVersion")]
    public required string AgentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If this token matches a previous request, Amazon Bedrock ignores the request, but does not return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Instructions that tell the agent what it should do and how it should interact with users.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instruction")]
    public string? Instruction { get; init; }

    /// <summary>
    /// The status of the agent and whether it is ready for use. The following statuses are possible: CREATING – The agent is being created. PREPARING – The agent is being prepared. PREPARED – The agent is prepared and ready to be invoked. NOT_PREPARED – The agent has been created but not yet prepared. FAILED – The agent API operation failed. UPDATING – The agent is being updated. DELETING – The agent is being deleted.
    /// </summary>
    [JsonPropertyName("agentStatus")]
    public required AgentStatus AgentStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The foundation model used for orchestration by the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foundationModel")]
    public string? FoundationModel { get; init; }

    /// <summary>
    /// The description of the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specifies the orchestration strategy for the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orchestrationType")]
    public OrchestrationType? OrchestrationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customOrchestration")]
    public CustomOrchestration? CustomOrchestration { get; init; }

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
    /// The time at which the agent was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time at which the agent was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The time at which the agent was last prepared.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preparedAt")]
    public DateTimeOffset? PreparedAt { get; init; }

    /// <summary>
    /// Contains reasons that the agent-related API that you invoked failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    /// <summary>
    /// Contains recommended actions to take for the agent-related API that you invoked to succeed.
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

    public virtual bool Equals(Agent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentId.ValueEquals(other.AgentId)
            && AgentName.ValueEquals(other.AgentName)
            && AgentArn.ValueEquals(other.AgentArn)
            && AgentVersion.ValueEquals(other.AgentVersion)
            && ClientToken.ValueEquals(other.ClientToken)
            && Instruction.ValueEquals(other.Instruction)
            && AgentStatus.ValueEquals(other.AgentStatus)
            && FoundationModel.ValueEquals(other.FoundationModel)
            && Description.ValueEquals(other.Description)
            && OrchestrationType.ValueEquals(other.OrchestrationType)
            && CustomOrchestration.ValueEquals(other.CustomOrchestration)
            && IdleSessionTtlInSeconds.ValueEquals(other.IdleSessionTtlInSeconds)
            && AgentResourceRoleArn.ValueEquals(other.AgentResourceRoleArn)
            && CustomerEncryptionKeyArn.ValueEquals(other.CustomerEncryptionKeyArn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && PreparedAt.ValueEquals(other.PreparedAt)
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
        hash.AddValue(AgentVersion);
        hash.AddValue(ClientToken);
        hash.AddValue(Instruction);
        hash.AddValue(AgentStatus);
        hash.AddValue(FoundationModel);
        hash.AddValue(Description);
        hash.AddValue(OrchestrationType);
        hash.AddValue(CustomOrchestration);
        hash.AddValue(IdleSessionTtlInSeconds);
        hash.AddValue(AgentResourceRoleArn);
        hash.AddValue(CustomerEncryptionKeyArn);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(PreparedAt);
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
