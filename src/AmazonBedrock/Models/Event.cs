using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record Event
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource containing the event.
    /// </summary>
    [JsonPropertyName("memoryId")]
    public required string MemoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the actor associated with the event.
    /// </summary>
    [JsonPropertyName("actorId")]
    public required string ActorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the session containing the event.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the event.
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the event occurred.
    /// </summary>
    [JsonPropertyName("eventTimestamp")]
    public required string EventTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The content payload of the event.
    /// </summary>
    [JsonPropertyName("payload")]
    public required IReadOnlyList<PayloadType> Payload
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("branch")]
    public Branch? Branch { get; init; }

    /// <summary>
    /// Metadata associated with an event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, MetadataValue>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Event? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MemoryId.ValueEquals(other.MemoryId)
            && ActorId.ValueEquals(other.ActorId)
            && SessionId.ValueEquals(other.SessionId)
            && EventId.ValueEquals(other.EventId)
            && EventTimestamp.ValueEquals(other.EventTimestamp)
            && Payload.ValueEquals(other.Payload)
            && Branch.ValueEquals(other.Branch)
            && Metadata.ValueEquals(other.Metadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MemoryId);
        hash.AddValue(ActorId);
        hash.AddValue(SessionId);
        hash.AddValue(EventId);
        hash.AddValue(EventTimestamp);
        hash.AddValue(Payload);
        hash.AddValue(Branch);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
