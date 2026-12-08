using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentsRequest
{
    /// <summary>
    /// A name for the agent that you create.
    /// </summary>
    [JsonPropertyName("agentName")]
    public required string AgentName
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
    /// The identifier for the model that you want to be used for orchestration by the agent you create. The modelId to provide depends on the type of model or throughput that you use: If you use a base model, specify the model ID or its ARN. For a list of model IDs for base models, see Amazon Bedrock base model IDs (on-demand throughput) in the Amazon Bedrock User Guide. If you use an inference profile, specify the inference profile ID or its ARN. For a list of inference profile IDs, see Supported Regions and models for cross-region inference in the Amazon Bedrock User Guide. If you use a provisioned
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foundationModel")]
    public string? FoundationModel { get; init; }

    /// <summary>
    /// A description of the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specifies the type of orchestration strategy for the agent. This is set to DEFAULT orchestration type, by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orchestrationType")]
    public OrchestrationTypeAgentsRequest? OrchestrationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customOrchestration")]
    public CustomOrchestration? CustomOrchestration { get; init; }

    /// <summary>
    /// The number of seconds for which Amazon Bedrock keeps information about a user's conversation with the agent. A user interaction remains active for the amount of time specified. If no conversation occurs during this time, the session expires and Amazon Bedrock deletes any data provided before the timeout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idleSessionTTLInSeconds")]
    public int? IdleSessionTtlInSeconds { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role with permissions to invoke API operations on the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentResourceRoleArn")]
    public string? AgentResourceRoleArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key with which to encrypt the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerEncryptionKeyArn")]
    public string? CustomerEncryptionKeyArn { get; init; }

    /// <summary>
    /// Any tags that you want to attach to the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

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
    /// The agent's collaboration role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentCollaboration")]
    public AgentCollaborationAgentsRequest? AgentCollaboration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentName.ValueEquals(other.AgentName)
            && ClientToken.ValueEquals(other.ClientToken)
            && Instruction.ValueEquals(other.Instruction)
            && FoundationModel.ValueEquals(other.FoundationModel)
            && Description.ValueEquals(other.Description)
            && OrchestrationType.ValueEquals(other.OrchestrationType)
            && CustomOrchestration.ValueEquals(other.CustomOrchestration)
            && IdleSessionTtlInSeconds.ValueEquals(other.IdleSessionTtlInSeconds)
            && AgentResourceRoleArn.ValueEquals(other.AgentResourceRoleArn)
            && CustomerEncryptionKeyArn.ValueEquals(other.CustomerEncryptionKeyArn)
            && Tags.ValueEquals(other.Tags)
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
        hash.AddValue(AgentName);
        hash.AddValue(ClientToken);
        hash.AddValue(Instruction);
        hash.AddValue(FoundationModel);
        hash.AddValue(Description);
        hash.AddValue(OrchestrationType);
        hash.AddValue(CustomOrchestration);
        hash.AddValue(IdleSessionTtlInSeconds);
        hash.AddValue(AgentResourceRoleArn);
        hash.AddValue(CustomerEncryptionKeyArn);
        hash.AddValue(Tags);
        hash.AddValue(PromptOverrideConfiguration);
        hash.AddValue(GuardrailConfiguration);
        hash.AddValue(MemoryConfiguration);
        hash.AddValue(AgentCollaboration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
