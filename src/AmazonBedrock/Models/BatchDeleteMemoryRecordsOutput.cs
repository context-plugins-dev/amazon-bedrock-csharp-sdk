using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BatchDeleteMemoryRecordsOutput
{
    /// <summary>
    /// A list of memory records that were successfully deleted during the batch operation.
    /// </summary>
    [JsonPropertyName("successfulRecords")]
    public required IReadOnlyList<MemoryRecordOutput> SuccessfulRecords
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of memory records that failed to be deleted, including error details for each failure.
    /// </summary>
    [JsonPropertyName("failedRecords")]
    public required IReadOnlyList<MemoryRecordOutput> FailedRecords
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDeleteMemoryRecordsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulRecords.ValueEquals(other.SuccessfulRecords)
            && FailedRecords.ValueEquals(other.FailedRecords)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulRecords);
        hash.AddValue(FailedRecords);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
