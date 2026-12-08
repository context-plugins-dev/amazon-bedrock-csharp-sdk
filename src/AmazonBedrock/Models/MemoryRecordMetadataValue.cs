using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record MemoryRecordMetadataValue
{
    /// <summary>
    /// A string value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stringValue")]
    public string? StringValue { get; init; }

    /// <summary>
    /// A list of string values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stringListValue")]
    public IReadOnlyList<string>? StringListValue { get; init; }

    /// <summary>
    /// A numeric value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberValue")]
    public double? NumberValue { get; init; }

    /// <summary>
    /// A timestamp value in ISO 8601 UTC format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateTimeValue")]
    public string? DateTimeValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemoryRecordMetadataValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StringValue.ValueEquals(other.StringValue)
            && StringListValue.ValueEquals(other.StringListValue)
            && NumberValue.ValueEquals(other.NumberValue)
            && DateTimeValue.ValueEquals(other.DateTimeValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StringValue);
        hash.AddValue(StringListValue);
        hash.AddValue(NumberValue);
        hash.AddValue(DateTimeValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
