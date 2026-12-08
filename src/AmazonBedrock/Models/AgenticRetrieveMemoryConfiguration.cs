using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgenticRetrieveMemoryConfiguration
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource to use. The resource must exist in your account and be in the ACTIVE state.
    /// </summary>
    [JsonPropertyName("memoryId")]
    public required string MemoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionBinding")]
    public AgenticRetrieveMemorySessionBinding? SessionBinding { get; init; }

    /// <summary>
    /// Specifies the long-term memory configuration the agent can retrieve from. The agent decides whether to retrieve and composes its own query. This field currently accepts at most one entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrievalConfigs")]
    public IReadOnlyList<AgenticRetrieveMemoryRetrievalConfig>? RetrievalConfigs { get; init; }

    /// <summary>
    /// Specifies whether the agent-generated answer is written back to the given short-term memory session, and applies only when sessionBinding is set. Valid values: DEFAULT (default) – Specifies that the question and the agent-generated answer are persisted to the session as a single event. This value requires generateResponse to be true. NONE – Specifies that the session is left unchanged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("persistenceMode")]
    public PersistenceMode? PersistenceMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgenticRetrieveMemoryConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MemoryId.ValueEquals(other.MemoryId)
            && SessionBinding.ValueEquals(other.SessionBinding)
            && RetrievalConfigs.ValueEquals(other.RetrievalConfigs)
            && PersistenceMode.ValueEquals(other.PersistenceMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MemoryId);
        hash.AddValue(SessionBinding);
        hash.AddValue(RetrievalConfigs);
        hash.AddValue(PersistenceMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
