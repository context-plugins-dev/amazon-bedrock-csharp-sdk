using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentsRequestInvokeInlineAgent
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Web Services KMS key to use to encrypt your inline agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerEncryptionKeyArn")]
    public string? CustomerEncryptionKeyArn { get; init; }

    /// <summary>
    /// The model identifier (ID) of the model to use for orchestration by the inline agent. For example, meta.llama3-1-70b-instruct-v1:0.
    /// </summary>
    [JsonPropertyName("foundationModel")]
    public required string FoundationModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The instructions that tell the inline agent what it should do and how it should interact with users.
    /// </summary>
    [JsonPropertyName("instruction")]
    public required string Instruction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of seconds for which the inline agent should maintain session information. After this time expires, the subsequent InvokeInlineAgent request begins a new session. A user interaction remains active for the amount of time specified. If no conversation occurs during this time, the session expires and the data provided before the timeout is deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idleSessionTTLInSeconds")]
    public int? IdleSessionTtlInSeconds { get; init; }

    /// <summary>
    /// A list of action groups with each action group defining the action the inline agent needs to carry out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionGroups")]
    public IReadOnlyList<BedrockAgentRuntimeAgentActionGroup>? ActionGroups { get; init; }

    /// <summary>
    /// Contains information of the knowledge bases to associate with.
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
    /// Defines how the inline collaborator agent handles information across multiple collaborator agents to coordinate a final response. The inline collaborator agent can also be the supervisor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentCollaboration")]
    public AgentCollaborationAgentsRequestInvokeInlineAgent? AgentCollaboration { get; init; }

    /// <summary>
    /// Settings for an inline agent collaborator called with InvokeInlineAgent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collaboratorConfigurations")]
    public IReadOnlyList<CollaboratorConfiguration>? CollaboratorConfigurations { get; init; }

    /// <summary>
    /// The name for the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentName")]
    public string? AgentName { get; init; }

    /// <summary>
    /// Specifies whether to end the session with the inline agent or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endSession")]
    public bool? EndSession { get; init; }

    /// <summary>
    /// Specifies whether to turn on the trace or not to track the agent's reasoning process. For more information, see Using trace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableTrace")]
    public bool? EnableTrace { get; init; }

    /// <summary>
    /// The prompt text to send to the agent. If you include returnControlInvocationResults in the sessionState field, the inputText field will be ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputText")]
    public string? InputText { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streamingConfigurations")]
    public StreamingConfigurations? StreamingConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptCreationConfigurations")]
    public PromptCreationConfigurations? PromptCreationConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inlineSessionState")]
    public InlineSessionState? InlineSessionState { get; init; }

    /// <summary>
    /// List of collaborator inline agents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collaborators")]
    public IReadOnlyList<Collaborator>? Collaborators { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bedrockModelConfigurations")]
    public InlineBedrockModelConfigurations? BedrockModelConfigurations { get; init; }

    /// <summary>
    /// Specifies the type of orchestration strategy for the agent. This is set to DEFAULT orchestration type, by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orchestrationType")]
    public OrchestrationTypeAgentsRequest? OrchestrationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customOrchestration")]
    public CustomOrchestration? CustomOrchestration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentsRequestInvokeInlineAgent? other)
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
            && EndSession.ValueEquals(other.EndSession)
            && EnableTrace.ValueEquals(other.EnableTrace)
            && InputText.ValueEquals(other.InputText)
            && StreamingConfigurations.ValueEquals(other.StreamingConfigurations)
            && PromptCreationConfigurations.ValueEquals(other.PromptCreationConfigurations)
            && InlineSessionState.ValueEquals(other.InlineSessionState)
            && Collaborators.ValueEquals(other.Collaborators)
            && BedrockModelConfigurations.ValueEquals(other.BedrockModelConfigurations)
            && OrchestrationType.ValueEquals(other.OrchestrationType)
            && CustomOrchestration.ValueEquals(other.CustomOrchestration)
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
        hash.AddValue(EndSession);
        hash.AddValue(EnableTrace);
        hash.AddValue(InputText);
        hash.AddValue(StreamingConfigurations);
        hash.AddValue(PromptCreationConfigurations);
        hash.AddValue(InlineSessionState);
        hash.AddValue(Collaborators);
        hash.AddValue(BedrockModelConfigurations);
        hash.AddValue(OrchestrationType);
        hash.AddValue(CustomOrchestration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
