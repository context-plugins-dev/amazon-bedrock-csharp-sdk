using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record RequestMetadataFilters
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

    /// <summary>
    /// Include results where all of the based filters match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("andAll")]
    public IReadOnlyList<RequestMetadataBaseFilters>? AndAll { get; init; }

    /// <summary>
    /// Include results where any of the base filters match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orAll")]
    public IReadOnlyList<RequestMetadataBaseFilters>? OrAll { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequestMetadataFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EqualsValue.ValueEquals(other.EqualsValue)
            && NotEquals.ValueEquals(other.NotEquals)
            && AndAll.ValueEquals(other.AndAll)
            && OrAll.ValueEquals(other.OrAll)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EqualsValue);
        hash.AddValue(NotEquals);
        hash.AddValue(AndAll);
        hash.AddValue(OrAll);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
