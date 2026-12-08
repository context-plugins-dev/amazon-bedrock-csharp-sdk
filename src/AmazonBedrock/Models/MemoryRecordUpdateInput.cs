using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MemoryRecordUpdateInput
{
    /// <summary>
    /// The unique ID of the memory record to be updated.
    /// </summary>
    [JsonPropertyName("memoryRecordId")]
    public required string MemoryRecordId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time at which the memory record was updated
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required string Timestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public MemoryContent? Content { get; init; }

    /// <summary>
    /// The updated list of namespace identifiers for categorizing the memory record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaces")]
    public IReadOnlyList<string>? Namespaces { get; init; }

    /// <summary>
    /// The namespaces of the source memory record being updated. This value is used for IAM condition key authorization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceNamespaces")]
    public IReadOnlyList<string>? SourceNamespaces { get; init; }

    /// <summary>
    /// The updated ID of the memory strategy that defines how this memory record is grouped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryStrategyId")]
    public string? MemoryStrategyId { get; init; }

    /// <summary>
    /// Metadata key-value pairs to be stored with the memory record.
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

    public virtual bool Equals(MemoryRecordUpdateInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MemoryRecordId.ValueEquals(other.MemoryRecordId)
            && Timestamp.ValueEquals(other.Timestamp)
            && Content.ValueEquals(other.Content)
            && Namespaces.ValueEquals(other.Namespaces)
            && SourceNamespaces.ValueEquals(other.SourceNamespaces)
            && MemoryStrategyId.ValueEquals(other.MemoryStrategyId)
            && Metadata.ValueEquals(other.Metadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MemoryRecordId);
        hash.AddValue(Timestamp);
        hash.AddValue(Content);
        hash.AddValue(Namespaces);
        hash.AddValue(SourceNamespaces);
        hash.AddValue(MemoryStrategyId);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
