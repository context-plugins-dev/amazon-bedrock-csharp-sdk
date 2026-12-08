using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MemoryRecordCreateInput
{
    /// <summary>
    /// A client-provided identifier for tracking this specific record creation request.
    /// </summary>
    [JsonPropertyName("requestIdentifier")]
    public required string RequestIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of namespace identifiers that categorize or group the memory record.
    /// </summary>
    [JsonPropertyName("namespaces")]
    public required IReadOnlyList<string> Namespaces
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
    /// Time at which the memory record was created.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required string Timestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the memory strategy that defines how this memory record is grouped.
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

    public virtual bool Equals(MemoryRecordCreateInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RequestIdentifier.ValueEquals(other.RequestIdentifier)
            && Namespaces.ValueEquals(other.Namespaces)
            && Content.ValueEquals(other.Content)
            && Timestamp.ValueEquals(other.Timestamp)
            && MemoryStrategyId.ValueEquals(other.MemoryStrategyId)
            && Metadata.ValueEquals(other.Metadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RequestIdentifier);
        hash.AddValue(Namespaces);
        hash.AddValue(Content);
        hash.AddValue(Timestamp);
        hash.AddValue(MemoryStrategyId);
        hash.AddValue(Metadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
