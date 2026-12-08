using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MemoryRecord
{
    /// <summary>
    /// The unique identifier of the memory record.
    /// </summary>
    [JsonPropertyName("memoryRecordId")]
    public required string MemoryRecordId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("content")]
    public required MemoryContent Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the memory strategy associated with this record.
    /// </summary>
    [JsonPropertyName("memoryStrategyId")]
    public required string MemoryStrategyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The namespaces associated with this memory record. Namespaces help organize and categorize memory records.
    /// </summary>
    [JsonPropertyName("namespaces")]
    public required IReadOnlyList<string> Namespaces
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the memory record was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp based on which the memory record was ingested. This reflects the time of the source content that the record was derived from, which can differ from createdAt, the time the record itself was written.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public string? Timestamp { get; init; }

    /// <summary>
    /// A map of metadata key-value pairs associated with a memory record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, MemoryRecordMetadataValue>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The timestamp at which the memory record expires and becomes eligible for deletion. This value is set when a record expiry (long-term memory time-to-live) applies to the record, either from the strategy the record belongs to or from a record expiry provided on the batch request that created or updated it. If the record has no expiry configured, this value is not present and the record does not expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresAt")]
    public string? ExpiresAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemoryRecord? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MemoryRecordId.ValueEquals(other.MemoryRecordId)
            && Content.ValueEquals(other.Content)
            && MemoryStrategyId.ValueEquals(other.MemoryStrategyId)
            && Namespaces.ValueEquals(other.Namespaces)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Timestamp.ValueEquals(other.Timestamp)
            && Metadata.ValueEquals(other.Metadata)
            && ExpiresAt.ValueEquals(other.ExpiresAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MemoryRecordId);
        hash.AddValue(Content);
        hash.AddValue(MemoryStrategyId);
        hash.AddValue(Namespaces);
        hash.AddValue(CreatedAt);
        hash.AddValue(Timestamp);
        hash.AddValue(Metadata);
        hash.AddValue(ExpiresAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
