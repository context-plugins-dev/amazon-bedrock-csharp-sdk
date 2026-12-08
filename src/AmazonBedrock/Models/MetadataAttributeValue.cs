using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record MetadataAttributeValue
{
    /// <summary>
    /// The type of the metadata attribute.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeMetadataAttributeValue Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value of the numeric metadata attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberValue")]
    public double? NumberValue { get; init; }

    /// <summary>
    /// The value of the Boolean metadata attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("booleanValue")]
    public bool? BooleanValue { get; init; }

    /// <summary>
    /// The value of the string metadata attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stringValue")]
    public string? StringValue { get; init; }

    /// <summary>
    /// An array of strings that define the value of the metadata attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stringListValue")]
    public IReadOnlyList<string>? StringListValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetadataAttributeValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && NumberValue.ValueEquals(other.NumberValue)
            && BooleanValue.ValueEquals(other.BooleanValue)
            && StringValue.ValueEquals(other.StringValue)
            && StringListValue.ValueEquals(other.StringListValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(NumberValue);
        hash.AddValue(BooleanValue);
        hash.AddValue(StringValue);
        hash.AddValue(StringListValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
