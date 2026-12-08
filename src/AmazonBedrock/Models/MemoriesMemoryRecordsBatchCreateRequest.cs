using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MemoriesMemoryRecordsBatchCreateRequest
{
    /// <summary>
    /// A list of memory record creation inputs to be processed in the batch operation.
    /// </summary>
    [JsonPropertyName("records")]
    public required IReadOnlyList<MemoryRecordCreateInput> Records
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotent processing of the batch request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordExpirySpecification")]
    public RecordExpirySpecification? RecordExpirySpecification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemoriesMemoryRecordsBatchCreateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Records.ValueEquals(other.Records)
            && ClientToken.ValueEquals(other.ClientToken)
            && RecordExpirySpecification.ValueEquals(other.RecordExpirySpecification)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Records);
        hash.AddValue(ClientToken);
        hash.AddValue(RecordExpirySpecification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
