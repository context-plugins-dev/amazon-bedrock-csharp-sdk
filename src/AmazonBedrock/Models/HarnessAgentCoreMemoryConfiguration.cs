using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessAgentCoreMemoryConfiguration
{
    /// <summary>
    /// The ARN of the AgentCore Memory resource.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The actor ID for memory operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actorId")]
    public string? ActorId { get; init; }

    /// <summary>
    /// The number of messages to retrieve from memory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messagesCount")]
    public int? MessagesCount { get; init; }

    /// <summary>
    /// The retrieval configuration for long-term memory, mapping namespace path templates to retrieval settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrievalConfig")]
    public IReadOnlyDictionary<string, HarnessAgentCoreMemoryRetrievalConfig>? RetrievalConfig
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessAgentCoreMemoryConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && ActorId.ValueEquals(other.ActorId)
            && MessagesCount.ValueEquals(other.MessagesCount)
            && RetrievalConfig.ValueEquals(other.RetrievalConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(ActorId);
        hash.AddValue(MessagesCount);
        hash.AddValue(RetrievalConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
