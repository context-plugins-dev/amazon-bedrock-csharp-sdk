using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record MemoriesEventsRequest
{
    /// <summary>
    /// The identifier of the actor associated with this event. An actor represents an entity that participates in sessions and generates events.
    /// </summary>
    [JsonPropertyName("actorId")]
    public required string ActorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the session in which this event occurs. A session represents a sequence of related events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionId")]
    public string? SessionId { get; init; }

    /// <summary>
    /// The timestamp when the event occurred. If not specified, the current time is used.
    /// </summary>
    [JsonPropertyName("eventTimestamp")]
    public required string EventTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The content payload of the event. This can include conversational data, JSON data, or binary content.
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
    /// A unique, case-sensitive identifier to ensure that the operation completes no more than one time. If this token matches a previous request, AgentCore ignores the request, but does not return an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The key-value metadata to attach to the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, MetadataValue>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Controls long-term memory extraction for this event. When set to SKIP, the event is stored in short-term memory but is excluded from long-term memory extraction. If not specified, the event is processed for extraction as usual.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extractionMode")]
    public ExtractionMode? ExtractionMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extractionConfig")]
    public ExtractionConfig? ExtractionConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemoriesEventsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActorId.ValueEquals(other.ActorId)
            && SessionId.ValueEquals(other.SessionId)
            && EventTimestamp.ValueEquals(other.EventTimestamp)
            && Payload.ValueEquals(other.Payload)
            && Branch.ValueEquals(other.Branch)
            && ClientToken.ValueEquals(other.ClientToken)
            && Metadata.ValueEquals(other.Metadata)
            && ExtractionMode.ValueEquals(other.ExtractionMode)
            && ExtractionConfig.ValueEquals(other.ExtractionConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActorId);
        hash.AddValue(SessionId);
        hash.AddValue(EventTimestamp);
        hash.AddValue(Payload);
        hash.AddValue(Branch);
        hash.AddValue(ClientToken);
        hash.AddValue(Metadata);
        hash.AddValue(ExtractionMode);
        hash.AddValue(ExtractionConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
