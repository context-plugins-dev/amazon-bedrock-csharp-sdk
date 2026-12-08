using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgenticRetrieveMemoryRetrievalConfig
{
    /// <summary>
    /// The namespace prefix to filter memory records by. The agent retrieves memory records in namespaces that start with the provided prefix. You must specify either namespace or namespacePath.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// The parent namespace to use for hierarchical retrievals. The agent retrieves all memory records whose namespace falls under the same parent hierarchy. You must specify either namespace or namespacePath.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespacePath")]
    public string? NamespacePath { get; init; }

    /// <summary>
    /// The extraction strategy ID that restricts retrieval to memory records produced by a single strategy. Omit this parameter to retrieve records from every strategy on the memory resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strategyId")]
    public string? StrategyId { get; init; }

    /// <summary>
    /// The metadata filter expressions that restrict retrieval to matching memory records. You can specify a maximum of 5 expressions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataFilters")]
    public IReadOnlyList<AgenticRetrieveMemoryMetadataFilter>? MetadataFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgenticRetrieveMemoryRetrievalConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Namespace.ValueEquals(other.Namespace)
            && NamespacePath.ValueEquals(other.NamespacePath)
            && StrategyId.ValueEquals(other.StrategyId)
            && MetadataFilters.ValueEquals(other.MetadataFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Namespace);
        hash.AddValue(NamespacePath);
        hash.AddValue(StrategyId);
        hash.AddValue(MetadataFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
