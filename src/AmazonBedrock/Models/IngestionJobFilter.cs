using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IngestionJobFilter
{
    /// <summary>
    /// The name of field or attribute to apply the filter.
    /// </summary>
    [JsonPropertyName("attribute")]
    public string Attribute { get; } = "STATUS";

    /// <summary>
    /// The operation to apply to the field or attribute.
    /// </summary>
    [JsonPropertyName("operator")]
    public string Operator { get; } = "EQ";

    /// <summary>
    /// A list of values that belong to the field or attribute.
    /// </summary>
    [JsonPropertyName("values")]
    public required IReadOnlyList<string> Values
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IngestionJobFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Attribute.ValueEquals(other.Attribute)
            && Operator.ValueEquals(other.Operator)
            && Values.ValueEquals(other.Values)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Attribute);
        hash.AddValue(Operator);
        hash.AddValue(Values);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
