using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record QueryGenerationContext
{
    /// <summary>
    /// An array of objects, each of which defines information about a table in the database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tables")]
    public IReadOnlyList<QueryGenerationTable>? Tables { get; init; }

    /// <summary>
    /// An array of objects, each of which defines information about example queries to help the query engine generate appropriate SQL queries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("curatedQueries")]
    public IReadOnlyList<CuratedQuery>? CuratedQueries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueryGenerationContext? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Tables.ValueEquals(other.Tables)
            && CuratedQueries.ValueEquals(other.CuratedQueries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Tables);
        hash.AddValue(CuratedQueries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
