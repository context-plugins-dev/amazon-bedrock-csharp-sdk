using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RedshiftQueryEngineAwsDataCatalogStorageConfiguration
{
    /// <summary>
    /// A list of names of the tables to use.
    /// </summary>
    [JsonPropertyName("tableNames")]
    public required IReadOnlyList<string> TableNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RedshiftQueryEngineAwsDataCatalogStorageConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TableNames.ValueEquals(other.TableNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TableNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
