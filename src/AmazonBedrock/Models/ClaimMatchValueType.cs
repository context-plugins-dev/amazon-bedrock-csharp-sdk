using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ClaimMatchValueType
{
    /// <summary>
    /// The string value to match for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchValueString")]
    public string? MatchValueString { get; init; }

    /// <summary>
    /// An array of strings to check for a match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchValueStringList")]
    public IReadOnlyList<string>? MatchValueStringList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClaimMatchValueType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MatchValueString.ValueEquals(other.MatchValueString)
            && MatchValueStringList.ValueEquals(other.MatchValueStringList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MatchValueString);
        hash.AddValue(MatchValueStringList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
