using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SearchCriteria
{
    /// <summary>
    /// The search query to use for finding relevant memory records.
    /// </summary>
    [JsonPropertyName("searchQuery")]
    public required string SearchQuery
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The memory strategy identifier to filter memory records by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryStrategyId")]
    public string? MemoryStrategyId { get; init; }

    /// <summary>
    /// The maximum number of top-scoring memory records to return. This value is used for semantic search ranking.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topK")]
    public int? TopK { get; init; }

    /// <summary>
    /// Filters to apply to metadata associated with a memory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataFilters")]
    public IReadOnlyList<MemoryMetadataFilterExpressionAmazonBedrockOperationsApi>? MetadataFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SearchQuery.ValueEquals(other.SearchQuery)
            && MemoryStrategyId.ValueEquals(other.MemoryStrategyId)
            && TopK.ValueEquals(other.TopK)
            && MetadataFilters.ValueEquals(other.MetadataFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SearchQuery);
        hash.AddValue(MemoryStrategyId);
        hash.AddValue(TopK);
        hash.AddValue(MetadataFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
