using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FixedSizeChunkingConfiguration
{
    /// <summary>
    /// The maximum number of tokens to include in a chunk.
    /// </summary>
    [JsonPropertyName("maxTokens")]
    public required int MaxTokens { get; init; }

    /// <summary>
    /// The percentage of overlap between adjacent chunks of a data source.
    /// </summary>
    [JsonPropertyName("overlapPercentage")]
    public required int OverlapPercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
