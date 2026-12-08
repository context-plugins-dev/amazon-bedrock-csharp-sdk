using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RequestMetadataBaseFilters
{
    /// <summary>
    /// Include results where the key equals the value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("equals")]
    public IReadOnlyDictionary<string, string>? EqualsValue
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Include results where the key does not equal the value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notEquals")]
    public IReadOnlyDictionary<string, string>? NotEquals
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequestMetadataBaseFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EqualsValue.ValueEquals(other.EqualsValue)
            && NotEquals.ValueEquals(other.NotEquals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EqualsValue);
        hash.AddValue(NotEquals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
