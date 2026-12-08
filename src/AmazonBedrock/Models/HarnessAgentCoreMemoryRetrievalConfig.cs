using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessAgentCoreMemoryRetrievalConfig
{
    /// <summary>
    /// The maximum number of memory entries to retrieve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topK")]
    public int? TopK { get; init; }

    /// <summary>
    /// The minimum relevance score for retrieved memories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relevanceScore")]
    public double? RelevanceScore { get; init; }

    /// <summary>
    /// The ID of the retrieval strategy to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strategyId")]
    public string? StrategyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
