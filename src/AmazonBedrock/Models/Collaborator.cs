using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record Collaborator
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the AWS KMS key that encrypts the inline collaborator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerEncryptionKeyArn")]
    public string? CustomerEncryptionKeyArn { get; init; }

    /// <summary>
    /// The foundation model used by the inline collaborator agent.
    /// </summary>
    [JsonPropertyName("foundationModel")]
    public required string FoundationModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Instruction that tell the inline collaborator agent what it should do and how it should interact with users.
    /// </summary>
    [JsonPropertyName("instruction")]
    public required string Instruction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of seconds for which the Amazon Bedrock keeps information about the user's conversation with the inline collaborator agent. A user interaction remains active for the amount of time specified. If no conversation occurs during this time, the session expires and Amazon Bedrock deletes any data provided before the timeout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idleSessionTTLInSeconds")]
    public int? IdleSessionTtlInSeconds { get; init; }

    /// <summary>
    /// List of action groups with each action group defining tasks the inline collaborator agent needs to carry out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionGroups")]
    public IReadOnlyList<BedrockAgentRuntimeAgentActionGroup>? ActionGroups { get; init; }

    /// <summary>
    /// Knowledge base associated with the inline collaborator agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("knowledgeBases")]
    public IReadOnlyList<BedrockAgentRuntimeKnowledgeBase>? KnowledgeBases { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailConfiguration")]
    public GuardrailConfigurationWithArn? GuardrailConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptOverrideConfiguration")]
    public PromptOverrideConfiguration? PromptOverrideConfiguration { get; init; }

    /// <summary>
    /// Defines how the inline supervisor agent handles information across multiple collaborator agents to coordinate a final response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentCollaboration")]
    public AgentCollaborationCollaborator? AgentCollaboration { get; init; }

    /// <summary>
    /// Settings of the collaborator agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collaboratorConfigurations")]
    public IReadOnlyList<CollaboratorConfiguration>? CollaboratorConfigurations { get; init; }

    /// <summary>
    /// Name of the inline collaborator agent which must be the same name as specified for collaboratorName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentName")]
    public string? AgentName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Collaborator? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomerEncryptionKeyArn.ValueEquals(other.CustomerEncryptionKeyArn)
            && FoundationModel.ValueEquals(other.FoundationModel)
            && Instruction.ValueEquals(other.Instruction)
            && IdleSessionTtlInSeconds.ValueEquals(other.IdleSessionTtlInSeconds)
            && ActionGroups.ValueEquals(other.ActionGroups)
            && KnowledgeBases.ValueEquals(other.KnowledgeBases)
            && GuardrailConfiguration.ValueEquals(other.GuardrailConfiguration)
            && PromptOverrideConfiguration.ValueEquals(other.PromptOverrideConfiguration)
            && AgentCollaboration.ValueEquals(other.AgentCollaboration)
            && CollaboratorConfigurations.ValueEquals(other.CollaboratorConfigurations)
            && AgentName.ValueEquals(other.AgentName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomerEncryptionKeyArn);
        hash.AddValue(FoundationModel);
        hash.AddValue(Instruction);
        hash.AddValue(IdleSessionTtlInSeconds);
        hash.AddValue(ActionGroups);
        hash.AddValue(KnowledgeBases);
        hash.AddValue(GuardrailConfiguration);
        hash.AddValue(PromptOverrideConfiguration);
        hash.AddValue(AgentCollaboration);
        hash.AddValue(CollaboratorConfigurations);
        hash.AddValue(AgentName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
