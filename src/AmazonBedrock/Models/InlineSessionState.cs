using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InlineSessionState
{
    /// <summary>
    /// Contains attributes that persist across a session and the values of those attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionAttributes")]
    public IReadOnlyDictionary<string, string>? SessionAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Contains attributes that persist across a session and the values of those attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptSessionAttributes")]
    public IReadOnlyDictionary<string, string>? PromptSessionAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Contains information about the results from the action group invocation. For more information, see Return control to the agent developer. If you include this field in the sessionState field, the inputText field will be ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("returnControlInvocationResults")]
    public IReadOnlyList<InvocationResultMember>? ReturnControlInvocationResults { get; init; }

    /// <summary>
    /// The identifier of the invocation of an action. This value must match the invocationId returned in the InvokeInlineAgent response for the action whose results are provided in the returnControlInvocationResults field. For more information, see Return control to the agent developer.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conversationHistory")]
    public ConversationHistory? ConversationHistory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InlineSessionState? other)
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
        hash.AddValue(ConversationHistory);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
