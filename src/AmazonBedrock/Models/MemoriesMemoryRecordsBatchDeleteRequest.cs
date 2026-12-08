using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MemoriesMemoryRecordsBatchDeleteRequest
{
    /// <summary>
    /// A list of memory record deletion inputs to be processed in the batch operation.
    /// </summary>
    [JsonPropertyName("records")]
    public required IReadOnlyList<MemoryRecordDeleteInput> Records
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemoriesMemoryRecordsBatchDeleteRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Records.ValueEquals(other.Records)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Records);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
