using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record RetrievalFilter
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("equals")]
    public FilterAttribute? EqualsValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notEquals")]
    public FilterAttribute? NotEquals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("greaterThan")]
    public FilterAttribute? GreaterThan { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("greaterThanOrEquals")]
    public FilterAttribute? GreaterThanOrEquals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lessThan")]
    public FilterAttribute? LessThan { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lessThanOrEquals")]
    public FilterAttribute? LessThanOrEquals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("in")]
    public FilterAttribute? In { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notIn")]
    public FilterAttribute? NotIn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startsWith")]
    public FilterAttribute? StartsWith { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listContains")]
    public FilterAttribute? ListContains { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stringContains")]
    public FilterAttribute? StringContains { get; init; }

    /// <summary>
    /// Knowledge base data sources are returned if their metadata attributes fulfill all the filter conditions inside this list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("andAll")]
    public IReadOnlyList<RetrievalFilter>? AndAll { get; init; }

    /// <summary>
    /// Knowledge base data sources are returned if their metadata attributes fulfill at least one of the filter conditions inside this list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orAll")]
    public IReadOnlyList<RetrievalFilter>? OrAll { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RetrievalFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EqualsValue.ValueEquals(other.EqualsValue)
            && NotEquals.ValueEquals(other.NotEquals)
            && GreaterThan.ValueEquals(other.GreaterThan)
            && GreaterThanOrEquals.ValueEquals(other.GreaterThanOrEquals)
            && LessThan.ValueEquals(other.LessThan)
            && LessThanOrEquals.ValueEquals(other.LessThanOrEquals)
            && In.ValueEquals(other.In)
            && NotIn.ValueEquals(other.NotIn)
            && StartsWith.ValueEquals(other.StartsWith)
            && ListContains.ValueEquals(other.ListContains)
            && StringContains.ValueEquals(other.StringContains)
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
        hash.AddValue(GreaterThan);
        hash.AddValue(GreaterThanOrEquals);
        hash.AddValue(LessThan);
        hash.AddValue(LessThanOrEquals);
        hash.AddValue(In);
        hash.AddValue(NotIn);
        hash.AddValue(StartsWith);
        hash.AddValue(ListContains);
        hash.AddValue(StringContains);
        hash.AddValue(AndAll);
        hash.AddValue(OrAll);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
