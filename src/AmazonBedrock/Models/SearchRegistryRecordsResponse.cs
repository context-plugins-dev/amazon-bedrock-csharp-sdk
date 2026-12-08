using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SearchRegistryRecordsResponse
{
    /// <summary>
    /// The list of registry records that match the search query, ordered by relevance.
    /// </summary>
    [JsonPropertyName("registryRecords")]
    public required IReadOnlyList<RegistryRecordSummary> RegistryRecords
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchRegistryRecordsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegistryRecords.ValueEquals(other.RegistryRecords)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegistryRecords);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
