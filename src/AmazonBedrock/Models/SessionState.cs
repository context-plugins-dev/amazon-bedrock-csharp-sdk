using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SessionState
{
    /// <summary>
    /// Contains attributes that persist across a session and the values of those attributes. If sessionAttributes are passed to a supervisor agent in multi-agent collaboration, it will be forwarded to all agent collaborators.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionAttributes")]
    public IReadOnlyDictionary<string, string>? SessionAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Contains attributes that persist across a prompt and the values of those attributes. In orchestration prompt template, these attributes replace the $prompt_session_attributes$ placeholder variable. For more information, see Prompt template placeholder variables. In multi-agent collaboration, the promptSessionAttributes will only be used by supervisor agent when $prompt_session_attributes$ is present in prompt template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptSessionAttributes")]
    public IReadOnlyDictionary<string, string>? PromptSessionAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Contains information about the results from the action group invocation. For more information, see Return control to the agent developer and Control session context. If you include this field, the inputText field will be ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("returnControlInvocationResults")]
    public IReadOnlyList<InvocationResultMember>? ReturnControlInvocationResults { get; init; }

    /// <summary>
    /// The identifier of the invocation of an action. This value must match the invocationId returned in the InvokeAgent response for the action whose results are provided in the returnControlInvocationResults field. For more information, see Return control to the agent developer and Control session context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invocationId")]
    public string? InvocationId { get; init; }

    /// <summary>
    /// Contains information about the files used by code interpreter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("files")]
    public IReadOnlyList<InputFile>? Files { get; init; }

    /// <summary>
    /// An array of configurations, each of which applies to a knowledge base attached to the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("knowledgeBaseConfigurations")]
    public IReadOnlyList<BedrockAgentRuntimeKnowledgeBaseConfiguration>? KnowledgeBaseConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conversationHistory")]
    public ConversationHistory? ConversationHistory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SessionState? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionAttributes.ValueEquals(other.SessionAttributes)
            && PromptSessionAttributes.ValueEquals(other.PromptSessionAttributes)
            && ReturnControlInvocationResults.ValueEquals(other.ReturnControlInvocationResults)
            && InvocationId.ValueEquals(other.InvocationId)
            && Files.ValueEquals(other.Files)
            && KnowledgeBaseConfigurations.ValueEquals(other.KnowledgeBaseConfigurations)
            && ConversationHistory.ValueEquals(other.ConversationHistory)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionAttributes);
        hash.AddValue(PromptSessionAttributes);
        hash.AddValue(ReturnControlInvocationResults);
        hash.AddValue(InvocationId);
        hash.AddValue(Files);
        hash.AddValue(KnowledgeBaseConfigurations);
        hash.AddValue(ConversationHistory);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
