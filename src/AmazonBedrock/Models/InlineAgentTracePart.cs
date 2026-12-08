using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InlineAgentTracePart
{
    /// <summary>
    /// The unique identifier of the session with the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionId")]
    public string? SessionId { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trace")]
    public Trace? Trace { get; init; }

    /// <summary>
    /// The caller chain for the trace part.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("callerChain")]
    public IReadOnlyList<Caller>? CallerChain { get; init; }

    /// <summary>
    /// The time that trace occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTime")]
    public DateTimeOffset? EventTime { get; init; }

    /// <summary>
    /// The collaborator name for the trace part.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collaboratorName")]
    public string? CollaboratorName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InlineAgentTracePart? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionId.ValueEquals(other.SessionId)
            && Trace.ValueEquals(other.Trace)
            && CallerChain.ValueEquals(other.CallerChain)
            && EventTime.ValueEquals(other.EventTime)
            && CollaboratorName.ValueEquals(other.CollaboratorName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionId);
        hash.AddValue(Trace);
        hash.AddValue(CallerChain);
        hash.AddValue(EventTime);
        hash.AddValue(CollaboratorName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
