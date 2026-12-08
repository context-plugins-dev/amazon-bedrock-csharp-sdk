using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record DayOfMonth
{
    /// <summary>
    /// A specific day of the month, from 1 to 28. Values are capped at 28, so a monthly sync runs in every month, including February.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dayNumber")]
    public int? DayNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastDayOfMonth")]
    public IReadOnlyDictionary<string, JsonElement>? LastDayOfMonth
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DayOfMonth? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DayNumber.ValueEquals(other.DayNumber)
            && LastDayOfMonth.ValueEquals(other.LastDayOfMonth)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DayNumber);
        hash.AddValue(LastDayOfMonth);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
