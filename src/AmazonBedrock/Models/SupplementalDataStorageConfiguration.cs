using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SupplementalDataStorageConfiguration
{
    /// <summary>
    /// A list of objects specifying storage locations for multimedia content (images, audio, and video) extracted from multimodal documents in your data source.
    /// </summary>
    [JsonPropertyName("storageLocations")]
    public required IReadOnlyList<SupplementalDataStorageLocation> StorageLocations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SupplementalDataStorageConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StorageLocations.ValueEquals(other.StorageLocations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StorageLocations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
