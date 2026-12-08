using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MemoryRecordSummary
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
    /// The namespaces associated with this memory record.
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
    /// The relevance score of the memory record when returned as part of a search result. Higher values indicate greater relevance to the search query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("score")]
    public double? Score { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemoryRecordSummary? other)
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
            && Score.ValueEquals(other.Score)
            && Timestamp.ValueEquals(other.Timestamp)
            && Metadata.ValueEquals(other.Metadata)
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
        hash.AddValue(Score);
        hash.AddValue(Timestamp);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
