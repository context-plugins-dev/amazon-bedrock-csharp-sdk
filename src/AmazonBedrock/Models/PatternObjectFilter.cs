using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PatternObjectFilter
{
    /// <summary>
    /// The supported object type or content type of the data source.
    /// </summary>
    [JsonPropertyName("objectType")]
    public required string ObjectType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of one or more inclusion regular expression patterns to include certain object types that adhere to the pattern. If you specify an inclusion and exclusion filter/pattern and both match a document, the exclusion filter takes precedence and the document isn’t crawled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inclusionFilters")]
    public IReadOnlyList<string>? InclusionFilters { get; init; }

    /// <summary>
    /// A list of one or more exclusion regular expression patterns to exclude certain object types that adhere to the pattern. If you specify an inclusion and exclusion filter/pattern and both match a document, the exclusion filter takes precedence and the document isn’t crawled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exclusionFilters")]
    public IReadOnlyList<string>? ExclusionFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PatternObjectFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ObjectType.ValueEquals(other.ObjectType)
            && InclusionFilters.ValueEquals(other.InclusionFilters)
            && ExclusionFilters.ValueEquals(other.ExclusionFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ObjectType);
        hash.AddValue(InclusionFilters);
        hash.AddValue(ExclusionFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
