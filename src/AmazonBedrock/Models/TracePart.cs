using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record TracePart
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
    /// The part's caller chain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("callerChain")]
    public IReadOnlyList<Caller>? CallerChain { get; init; }

    /// <summary>
    /// The time of the trace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTime")]
    public DateTimeOffset? EventTime { get; init; }

    /// <summary>
    /// The part's collaborator name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collaboratorName")]
    public string? CollaboratorName { get; init; }

    /// <summary>
    /// The unique identifier of the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentId")]
    public string? AgentId { get; init; }

    /// <summary>
    /// The unique identifier of the alias of the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentAliasId")]
    public string? AgentAliasId { get; init; }

    /// <summary>
    /// The version of the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentVersion")]
    public string? AgentVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TracePart? other)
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
            && AgentId.ValueEquals(other.AgentId)
            && AgentAliasId.ValueEquals(other.AgentAliasId)
            && AgentVersion.ValueEquals(other.AgentVersion)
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
        hash.AddValue(AgentId);
        hash.AddValue(AgentAliasId);
        hash.AddValue(AgentVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
